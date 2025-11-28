using InnLex.Data.Query.Attributes;
using InnLex.Data.Query.Models;
using Newtonsoft.Json.Linq;
using System.Reflection;
using InnLex.Shared.Extensions;
using Dapper;

namespace InnLex.Data.Query
{
    public class QueryBuilder<T>
    {
        private readonly List<string> _whereList = new();
        private readonly List<string> _additionalWhereList = new();
        private readonly Dictionary<string, object> _parametersList = new();

        public TReturnType? GetFilterValue<TReturnType>(TableFilterModel tableFilterModel, string filterName, Predicate<TableFilterContext> predicate)
        {
            List<(string key, TableFilterContext filter)> filters = new();

            if (tableFilterModel.Filters != null && tableFilterModel.Filters.Any())
            {
                foreach (KeyValuePair<string, object> filter in tableFilterModel.Filters)
                {
                    JToken jToken = JToken.Parse(filter.Value.ToString()!);
                    if (jToken is not JArray)
                    {
                        if (jToken is JObject)
                        {
                            TableFilterContext value = jToken.ToObject<TableFilterContext>() ?? new();
                            filters.Add((filter.Key, value));
                        }
                    }
                    else
                    {
                        List<TableFilterContext> values = jToken.ToObject<List<TableFilterContext>>() ?? new();
                        values.ForEach(x => filters.Add((filter.Key, x)));
                    }
                }
            }

            var filterContext = filters.Where(x => x.key == filterName).Select(x => x.filter).ToList().Find(predicate);

            if (filterContext != null)
                return (TReturnType)filterContext.Value;

            return default;
        }

        public string BuildArguments(TableFilterModel tableFilterModel, bool addPagination = true)
        {
            _whereList.Clear();

            if (tableFilterModel.Filters != null && tableFilterModel.Filters.Any())
            {
                foreach (KeyValuePair<string, object> filter in tableFilterModel.Filters)
                {
                    JToken jToken = JToken.Parse(filter.Value.ToString()!);
                    if (jToken is not JArray)
                    {
                        if (jToken is JObject)
                        {
                            TableFilterContext value = jToken.ToObject<TableFilterContext>() ?? new();
                            Filter(filter.Key, value);
                        }
                    }
                    else
                    {
                        List<TableFilterContext> values = jToken.ToObject<List<TableFilterContext>>() ?? new();
                        Filters(filter.Key, values);
                    }
                }
            }

            _whereList.RemoveAll(x => x == "");

            if (_additionalWhereList.Count > 0)
                _whereList.AddRange(_additionalWhereList);

            var arguments = "";

            if (_whereList.Count > 0)
            {
                arguments = @$"
                WHERE
                    ({string.Join(") AND (", _whereList)})
            ";
            }

            if (addPagination)
            {
                arguments += "ORDER BY ";

                if ((tableFilterModel.SortField ?? "") != "")
                {
                    var propertyName = tableFilterModel.SortField!.FirstCharToUpper();
                    var propertyOrderBy = GetProperty(tableFilterModel.SortField!.FirstCharToUpper());

                    if (IsStringProperty(propertyName))
                        arguments += $"CAST({propertyOrderBy} AS NVARCHAR(MAX)) ";
                    else
                        arguments += $"{propertyOrderBy} ";
                }
                else
                {
                    var defaultSortColumn = GetProperty("Id");

                    if (defaultSortColumn != "")
                        arguments += $"{defaultSortColumn} ";
                    else
                        arguments += "1 ";
                }

                arguments += @$"
                {(tableFilterModel.SortOrder == 1 ? "ASC" : "DESC")}
                OFFSET {tableFilterModel.First} ROWS
                FETCH NEXT {tableFilterModel.Rows} ROWS ONLY;
            ";
            }

            return arguments;
        }

        private void Filter(string key, TableFilterContext value)
        {
            var where = Where(key, value);

            if (where != null)
                _whereList.Add(where);
        }

        private void Filters(string key, IEnumerable<TableFilterContext> values)
        {
            var @operator = values.First().Operator.ToUpper();

            var filters = new List<string>();

            foreach (var filterContext in values)
            {
                var where = Where(key, filterContext);

                if (where != "")
                    filters.Add(where);
            }

            if (filters.Count == 0)
                return;

            if (filters.Count == 1)
                _whereList.Add(filters.First());
            else
                _whereList.Add(string.Join($" {@operator} ", filters));
        }

        private string Where(string key, TableFilterContext value)
        {
            if (value.Value == null)
                return string.Empty;

            var parameterName = $"@par{_parametersList.Count + 1}{key}";

            if (_parametersList.ContainsKey(parameterName))
                parameterName = $"{parameterName}{_parametersList.Keys.Count(x => x == parameterName) + 1}";

            value.Value = QueryBuilder<T>.CheckDateTime(value.Value);

            _parametersList.Add(parameterName, value.Value);

            var propertyName = key.FirstCharToUpper();

            string where = $"{GetProperty(propertyName)} ";

            if (QueryBuilder<T>.IsBooleanProperty(propertyName))
            {
                where = $"{where} = {parameterName}";
                return where;
            }

            if (QueryBuilder<T>.IsStringProperty(propertyName))
                where = $"CAST({where} AS NVARCHAR(MAX)) COLLATE Latin1_General_CI_AI ";

            where += value.MatchMode switch
            {
                MatchMode.ConstantTypeMatchModeStartsWith => $"LIKE {parameterName} + '%'",
                MatchMode.ConstantTypeMatchModeContains or MatchMode.ConstantTypeMatchModeIn => $"LIKE '%' + {parameterName} + '%'",
                MatchMode.ConstantTypeMatchModeEndsWith => $"LIKE '%' + {parameterName}",
                MatchMode.ConstantTypeMatchModeEquals => $"= {parameterName}",
                MatchMode.ConstantTypeMatchModeNotContains => $"NOT LIKE '%' + {parameterName} + '%'",
                MatchMode.ConstantTypeMatchModeNotEquals => $"<> {parameterName}",
                MatchMode.ConstantTypeMatchModeDateIs => $"= {parameterName}",
                MatchMode.ConstantTypeMatchModeDateIsNot => $"<> {parameterName}",
                MatchMode.ConstantTypeMatchModeDateBefore or MatchMode.ConstantTypeMatchModeLessThan => $"< {parameterName}",
                MatchMode.ConstantTypeMatchModeDateAfter or MatchMode.ConstantTypeMatchModeGreaterThan => $"> {parameterName}",
                MatchMode.ConstantTypeMatchModeDateBeforeOrEqual or MatchMode.ConstantTypeMatchModeLessOrEqualsThan => $"<= {parameterName}",
                MatchMode.ConstantTypeMatchModeDateAfterOrEqual or MatchMode.ConstantTypeMatchModeGreaterOrEqualsThan => $">= {parameterName}",
                _ => throw new ArgumentException("Invalid match mode!"),
            };

            return where;
        }

        private static object CheckDateTime(object value)
        {
            if (value is DateTime date)
                return date.Date;

            return value;
        }

        public void AdditionalWhereList(List<string> whereList) => _additionalWhereList.AddRange(whereList);

        private string GetProperty(string propertyName)
        {
            var defaultTableAlias = QueryBuilder<T>.DefaultTableAlias();

            var property = typeof(T).GetProperty(propertyName);

            if (property == null)
                return string.Empty;

            var tableAlias = defaultTableAlias == string.Empty ? "" : $"{defaultTableAlias}.";

            AttributeQueryAlias? attributeQueryAlias = (AttributeQueryAlias?)property.GetCustomAttributes(typeof(AttributeQueryAlias), true).FirstOrDefault();

            if (attributeQueryAlias != null)
                tableAlias = $"{attributeQueryAlias.Alias}.";

            AttributeEnumReference? attributeEnumReference = (AttributeEnumReference?)property.GetCustomAttributes(typeof(AttributeEnumReference), true).FirstOrDefault();

            AttributeListReference? attributeListReference = (AttributeListReference?)property.GetCustomAttributes(typeof(AttributeListReference), true).FirstOrDefault();

            if (attributeEnumReference == null && attributeListReference == null)
                propertyName = $"{tableAlias}{propertyName}";

            if (attributeEnumReference != null)
                propertyName = CaseEnumBuild(attributeEnumReference.PropertyName, tableAlias, true);

            if (attributeListReference != null)
                propertyName = CaseListBuild(propertyName, attributeListReference.PropertyReference, tableAlias, true);

            return propertyName;
        }

        private static string DefaultTableAlias()
        {
            var attribute = typeof(T).GetCustomAttributes(typeof(AttributeQueryAlias), true).FirstOrDefault();

            if (attribute == null)
                return string.Empty;

            var attributeQuery = (AttributeQueryAlias)attribute;

            return attributeQuery.Alias;
        }

        private static bool IsStringProperty(string propertyName)
        {
            var property = typeof(T).GetProperty(propertyName) ?? throw new ArgumentException("Invalid property name");

            if (property.PropertyType == typeof(string))
                return true;

            return false;
        }

        private static bool IsBooleanProperty(string propertyName)
        {
            var property = typeof(T).GetProperty(propertyName) ?? throw new ArgumentException("Invalid property name");

            if (property.PropertyType == typeof(bool))
                return true;

            return false;
        }

        public string CaseEnumBuild(string propertyName, string tableAlias, bool isCondition) => CaseEnumBuild(propertyName, "", tableAlias, isCondition);

        public string CaseEnumBuild(string propertyName, string propertyAlias, string tableAlias, bool isCondition = false)
        {
            var property = typeof(T).GetProperty(propertyName);

            if (property == null)
                return string.Empty;

            var caseString = @$"
            {(isCondition ? "(" : "")}CASE
        ";

            if (tableAlias != "" && tableAlias.Last() != '.')
                tableAlias += '.';

            var enumValues = Enum.GetValues(property.PropertyType);

            foreach (var value in enumValues)
            {
                caseString += @$"
                    WHEN {tableAlias}{propertyName} = {(int)value} THEN '{((Enum)value).GetName()}'
                ";
            }

            caseString += @$"
            END{(isCondition ? ")" : $" AS [{propertyAlias}]")}
        ";

            return caseString;
        }

        public string CaseListBuild(string propertyName, string propertyReference, string tableAlias, bool isCondition = false)
        {
            var property = typeof(T).GetProperty(propertyName);

            if (property == null)
                return string.Empty;

            var caseString = @$"
            {(isCondition ? "(" : "")}CASE
        ";

            if (tableAlias != "" && tableAlias.Last() != '.')
                tableAlias += '.';

            var attributeListReference = property.GetCustomAttribute<AttributeListReference>();

            if (attributeListReference == null)
                return string.Empty;

            var propertList = typeof(T).GetField(attributeListReference.PropertyName, BindingFlags.NonPublic | BindingFlags.Static);

            if (propertList == null)
                return string.Empty;

            if (propertList.GetValue(null) is not List<(object, object)> propertyListValues)
                return string.Empty;

            foreach (var value in propertyListValues)
            {
                caseString += @$"
                WHEN {tableAlias}{propertyReference} = '{value.Item1}' THEN '{value.Item2}'
            ";
            }

            caseString += @$"
            END{(isCondition ? ")" : $" AS [{propertyName}]")}
        ";

            return caseString;
        }

        public List<KeyValuePair<string, object>> Parameters => _parametersList.AsList();

        private static partial class MatchMode
        {
            public const string ConstantTypeMatchModeStartsWith = "startsWith";
            public const string ConstantTypeMatchModeContains = "contains";
            public const string ConstantTypeMatchModeNotContains = "notContains";
            public const string ConstantTypeMatchModeEndsWith = "endsWith";
            public const string ConstantTypeMatchModeEquals = "equals";
            public const string ConstantTypeMatchModeNotEquals = "notEquals";
            public const string ConstantTypeMatchModeIn = "in";
            public const string ConstantTypeMatchModeLessThan = "lt";
            public const string ConstantTypeMatchModeLessOrEqualsThan = "lte";
            public const string ConstantTypeMatchModeGreaterThan = "gt";
            public const string ConstantTypeMatchModeGreaterOrEqualsThan = "gte";
            public const string ConstantTypeMatchModeBetween = "between";
            public const string ConstantTypeMatchModeIs = "is";
            public const string ConstantTypeMatchModeIsNot = "isNot";
            public const string ConstantTypeMatchModeBefore = "before";
            public const string ConstantTypeMatchModeAfter = "after";
            public const string ConstantTypeMatchModeDateIs = "dateIs";
            public const string ConstantTypeMatchModeDateIsNot = "dateIsNot";
            public const string ConstantTypeMatchModeDateBefore = "dateBefore";
            public const string ConstantTypeMatchModeDateBeforeOrEqual = "dateBeforeOrEqual";
            public const string ConstantTypeMatchModeDateAfter = "dateAfter";
            public const string ConstantTypeMatchModeDateAfterOrEqual = "dateAfterOrEqual";
        }
    }
}

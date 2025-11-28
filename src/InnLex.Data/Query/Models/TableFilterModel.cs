namespace InnLex.Data.Query.Models
{
    public class TableFilterModel
    {
        public Dictionary<string, object> Filters { get; set; } = new Dictionary<string, object>();
        public int First { get; set; }
        public int Rows { get; set; }
        public string SortField { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public List<TableFilterSortMeta> MultiSortMeta { get; set; } = new List<TableFilterSortMeta>();
        public Dictionary<string, object>? Args { get; set; } = null;
    }
}

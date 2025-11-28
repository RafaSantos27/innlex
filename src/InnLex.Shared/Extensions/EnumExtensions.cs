using InnLex.Shared.Attributes;

namespace InnLex.Shared.Extensions
{
    public static class EnumExtensions
    {
        public static string GetName(this Enum value)
        {
            var enumType = value.GetType();
            var name = Enum.GetName(enumType, value);
            return enumType?.GetField(name ?? "")?.GetCustomAttributes(false).OfType<EnumName>().SingleOrDefault()?.Name ?? "";
        }

        public static Dictionary<int, string> GetList<T>() where T : Enum
        {
            Type enumType = typeof(T);

            var list = new Dictionary<int, string>();

            foreach (var value in Enum.GetValues(enumType))
            {
                if (value != null)
                {
                    var key = (int)Enum.Parse(typeof(T), value.ToString()!);
                    var name = enumType?.GetField(value.ToString()!)?.GetCustomAttributes(false).OfType<EnumName>().Single()?.Name ?? "";

                    list.Add(key, name);
                }
            }

            return list;
        }
    }
}

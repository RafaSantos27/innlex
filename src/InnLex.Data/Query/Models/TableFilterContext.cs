namespace InnLex.Data.Query.Models
{
    public class TableFilterContext
    {
        public object Value { get; set; } = string.Empty;
        public string MatchMode { get; set; } = string.Empty;
        public string Operator { get; set; } = string.Empty;
    }
}

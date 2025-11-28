namespace InnLex.Api.Dtos
{
    public class PagedResultDto<T> where T : class
    {
        public IEnumerable<T> List { get; set; } = new List<T>();
        public int TotalResults { get; set; }
    }
}

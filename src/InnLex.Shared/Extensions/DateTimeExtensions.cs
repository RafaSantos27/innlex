namespace InnLex.Shared.Extensions
{
    public static class DateTimeExtensions
    {
        public static DateTime AddTime(this DateTime date, DateTime? time, bool ignoreSeconds = true)
        {
            if (time == null)
                return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0);
            else
                return new DateTime(date.Year, date.Month, date.Day, ((DateTime)time).Hour, ((DateTime)time).Minute, ignoreSeconds ? 0 : ((DateTime)time).Second);
        }
    }
}

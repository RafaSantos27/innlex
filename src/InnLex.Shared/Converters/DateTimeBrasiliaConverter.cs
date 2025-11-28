using Newtonsoft.Json;

namespace InnLex.Shared.Converters
{
    public class DateTimeBrasiliaConverter : JsonConverter<DateTime?>
    {
        private static readonly TimeSpan BrasiliaOffset = new TimeSpan(-3, 0, 0);

        public override DateTime? ReadJson(JsonReader reader, Type objectType, DateTime? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.Value == null)
                return null;

            DateTime utcDateTime = DateTime.Parse(reader.Value?.ToString()!);

            DateTime brasiliaDateTime = utcDateTime.Add(BrasiliaOffset);

            return brasiliaDateTime;
        }

        public override void WriteJson(JsonWriter writer, DateTime? value, JsonSerializer serializer)
        {
            if (!value.HasValue)
            {
                writer.WriteNull();
                return;
            }

            DateTime utcDateTime = value.Value;

            writer.WriteValue(utcDateTime.ToString("o"));
        }
    }
}

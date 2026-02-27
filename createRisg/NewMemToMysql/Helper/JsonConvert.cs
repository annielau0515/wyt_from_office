using System.Text.Json.Serialization;
using System.Text.Json;

namespace NewMemToMysql.Helper
{
    public class AudienceConverter : JsonConverter<object>
    {
        public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (JsonDocument doc = JsonDocument.ParseValue(ref reader))
            {
                return doc.RootElement.ValueKind switch
                {
                    JsonValueKind.String => doc.RootElement.GetString(),
                    JsonValueKind.Array => doc.RootElement.EnumerateArray().Select(e => e.ToString()).ToList(),
                    _ => doc.RootElement.GetRawText()
                };
            }
        }

        public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
            => JsonSerializer.Serialize(writer, value, options);
    }
    public class FlexibleAudienceConverter : JsonConverter<object>
    {
        public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (JsonDocument doc = JsonDocument.ParseValue(ref reader))
            {
                return doc.RootElement.ValueKind switch
                {
                    JsonValueKind.String => doc.RootElement.GetString(),
                    JsonValueKind.Array => doc.RootElement.EnumerateArray()
                        .Select(e => e.ToString())
                        .ToList(),
                    _ => doc.RootElement.GetRawText()
                };
            }
        }

        public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
            => JsonSerializer.Serialize(writer, value, options);
    }

    public class UnixTimestampConverter : JsonConverter<DateTimeOffset>
    {
        public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TryGetDouble(out var seconds))
            {
                return DateTimeOffset.FromUnixTimeSeconds((long)seconds);
            }
            return default;
        }

        public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
            => writer.WriteNumberValue(value.ToUnixTimeSeconds());
    }
}

using System.Text.Json;
using System.Text.Json.Serialization;

public class TimeSpanToStringConverter : JsonConverter<TimeSpan>
{
    private static readonly string[] Formats = new[] { @"hh\:mm", @"hh\:mm\:ss", @"HH\:mm", @"HH\:mm\:ss" };

    public override TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var str = reader.GetString();
        if (TimeSpan.TryParseExact(str, Formats, null, out var result))
        {
            return result;
        }

        throw new JsonException($"Invalid TimeSpan format: {str}");
    }

    public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(@"hh\:mm"));
    }
}

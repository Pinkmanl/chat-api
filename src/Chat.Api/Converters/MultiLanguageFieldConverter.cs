using Chat.Api.Domain.Entities.Common;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Chat.Api.Converters;

public class MultiLanguageFieldConverter(IHttpContextAccessor contextAccessor) : JsonConverter<MultiLanguageField>
{
    public override MultiLanguageField Read(ref Utf8JsonReader reader, Type typeToConvert,
        JsonSerializerOptions options)
    {
        var mlf = Activator.CreateInstance(typeToConvert);

        while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
        {
            var propName = reader.GetString();
            
            var prop = typeToConvert.GetProperties()
                .FirstOrDefault(x => x.Name.Equals(propName, StringComparison.InvariantCultureIgnoreCase));
            
            reader.Read();
            
            if (prop is not null)
                prop.SetValue(mlf, reader.GetString());
        }

        return (MultiLanguageField)mlf!;
    }

    public override void Write(Utf8JsonWriter writer, MultiLanguageField value, JsonSerializerOptions options)
    {
        var langCode = contextAccessor.HttpContext!.Request.Headers["Accept-Language"].FirstOrDefault();
        var defaultValue = value.Uz ?? value.Ru ?? value.En ?? value.Cyrl;
        switch (langCode)
        {
            case "UZ":
                writer.WriteStringValue(value.Uz ?? defaultValue);
                break;
            case "RU":
                writer.WriteStringValue(value.Ru ?? defaultValue);
                break;
            case "EN":
                writer.WriteStringValue(value.En ?? defaultValue);
                break;
            case "UZ-CYRL":
                writer.WriteStringValue(value.Cyrl ?? defaultValue);
                break;
            default:
                writer.WriteRawValue(value.ToString(), true);
                break;
        }
    }
}
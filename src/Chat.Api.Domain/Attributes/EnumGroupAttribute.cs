using Chat.Api.Domain.Entities.Common;

namespace Chat.Api.Domain.Attributes;

public class EnumGroupAttribute : Attribute
{
    public MultiLanguageField GroupName { get; set; }

    public EnumGroupAttribute(object name)
    {
        GroupName = name.ToString() ?? "Default";
    }

    public EnumGroupAttribute(MultiLanguageField name)
    {
        GroupName = name;
    }

    public EnumGroupAttribute(string? nameUz, string? nameEng, string? nameRu, string? nameCyrl)
    {
        GroupName = new MultiLanguageField()
        {
            En = nameEng ?? string.Empty,
            Ru = nameRu ?? string.Empty,
            Uz = nameUz ?? string.Empty,
            Cyrl = nameCyrl ?? string.Empty,
        };
    }

    public EnumGroupAttribute(string name)
    {
        GroupName = name;
    }

    public EnumGroupAttribute()
    {
        GroupName = "Default";
    }
}
using System.ComponentModel.DataAnnotations;
using Chat.Api.Application.Helpers;
using Chat.Api.Application.Services.Localization;
using Microsoft.Extensions.DependencyInjection;

namespace Chat.Api.Application.Attributes;

public class LocalizedPasswordAttribute : RegularExpressionAttribute
{
    public LocalizedPasswordAttribute()
        : base(@"^[A-Za-z0-9]{8,}$") 
    {
    }

    public override string FormatErrorMessage(string name)
    {
        if (ServiceProviderContainer.Current == null)
            return base.FormatErrorMessage(name);

        var localizationService = ServiceProviderContainer.Current.GetService<ILocalizationService>();
        var message = localizationService?["Validation.Password"];
        return message ?? ErrorMessage ?? "Password format is invalid.";
    }
}

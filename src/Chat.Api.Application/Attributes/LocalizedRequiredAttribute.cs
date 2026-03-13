using Chat.Api.Application.Helpers;
using Chat.Api.Application.Services.Localization;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;

namespace Chat.Api.Application.Attributes;

public class LocalizedRequiredAttribute : RequiredAttribute
{
    public override string FormatErrorMessage(string name)
    {
        if (ServiceProviderContainer.Current == null)
            return base.FormatErrorMessage(name);

        var localizationService = ServiceProviderContainer.Current.GetService<ILocalizationService>();
        var message = localizationService?["Validation.Required"];
        return string.Format(message ?? ErrorMessage ?? "{0} is required.", name);
    }
}








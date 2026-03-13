using System.ComponentModel.DataAnnotations;
using Chat.Api.Application.Helpers;
using Chat.Api.Application.Services.Localization;
using Microsoft.Extensions.DependencyInjection;

namespace Chat.Api.Application.Attributes;

public class LocalizedMinLengthAttribute : MinLengthAttribute
{
    public LocalizedMinLengthAttribute(int length) : base(length) { }
    public override string FormatErrorMessage(string name)
    {
        if (ServiceProviderContainer.Current == null)
            return base.FormatErrorMessage(name);

        var localizationService = ServiceProviderContainer.Current.GetService<ILocalizationService>();
        var message = localizationService?["Validation.MinLength"];
        return string.Format(message ?? ErrorMessage ?? "{0} must be at least {1} characters.", name, Length);
    }
}

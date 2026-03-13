using System.ComponentModel.DataAnnotations;
using Chat.Api.Application.Helpers;
using Chat.Api.Application.Services.Localization;
using Microsoft.Extensions.DependencyInjection;

namespace Chat.Api.Application.Attributes;

public class LocalizedRangeAttribute : RangeAttribute
{
    public LocalizedRangeAttribute(long minimum, long maximum) : base(minimum, maximum) { }

    public override string FormatErrorMessage(string name)
    {
        if (ServiceProviderContainer.Current == null)
            return base.FormatErrorMessage(name);

        var localizationService = ServiceProviderContainer.Current.GetService<ILocalizationService>();
        var message = localizationService?["Validation.Range"];
        return string.Format(message ?? ErrorMessage ?? "{0} must be between {1} and {2}.", name, Minimum, Maximum);
    }
}

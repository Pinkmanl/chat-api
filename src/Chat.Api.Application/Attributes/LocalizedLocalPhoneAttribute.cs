using Chat.Api.Application.Helpers;
using Chat.Api.Application.Services.Localization;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;

namespace Chat.Api.Application.Attributes;

public class LocalizedLocalPhoneAttribute : RegularExpressionAttribute
{
    public LocalizedLocalPhoneAttribute()
        : base(@"^\+998([-| ])?(90|91|93|94|95|98|99|33|97|71|77|20|88|33|75|50)([-| ])?(\d{3})([-| ])?(\d{2})([-| ])?(\d{2})$")
    {
    }
    public override string FormatErrorMessage(string name)
    {
        if (ServiceProviderContainer.Current == null)
            return base.FormatErrorMessage(name);

        var localizationService = ServiceProviderContainer.Current.GetService<ILocalizationService>();
        var message = localizationService?["Validation.Phone"];
        return message ?? ErrorMessage ?? "Invalid phone number format.";
    }
}

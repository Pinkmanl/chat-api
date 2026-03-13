namespace Chat.Api.Application.Services.Localization;

public interface ILocalizationService
{
    string this[string key] { get; }
}
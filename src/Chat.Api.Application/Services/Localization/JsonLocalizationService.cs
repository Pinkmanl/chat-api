using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Chat.Api.Application.Services.Localization;

public class JsonLocalizationService : ILocalizationService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IWebHostEnvironment _env;
    private readonly string _resourceFolder;

    // Cache loaded dictionaries per language
    private readonly Dictionary<string, Dictionary<string, string>> _localizations 
        = new();

    public JsonLocalizationService(
        IHttpContextAccessor httpContextAccessor,
        IWebHostEnvironment env)
    {
        _httpContextAccessor = httpContextAccessor;
        _env = env;
        _resourceFolder = "Resources";
    }

    public string this[string key]
    {
        get
        {
            var lang = GetCurrentCulture();
            if (!_localizations.TryGetValue(lang, out var dict))
            {
                dict = LoadLocalization(lang);
                _localizations[lang] = dict;
            }

            return dict.TryGetValue(key, out var value) ? value : key;
        }
    }

    private Dictionary<string, string> LoadLocalization(string lang)
    {
        var path = Path.Combine(_env.ContentRootPath, _resourceFolder, $"{lang.ToLower()}.json");
        if (!File.Exists(path)) return new();

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();
    }

    private string GetCurrentCulture()
    {
        var cultureHeader = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
        if (!string.IsNullOrEmpty(cultureHeader))
        {
            var lang = cultureHeader.Split(',')[0].Trim();
            return lang;
        }

        return "en"; // fallback
    }
}
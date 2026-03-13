namespace Chat.Api.Domain.Models;

public record RuleEngineResult
{
    public bool IsSuccess { get; set; }
    public Dictionary<string, object> Result { get; set; } = new();
    public string? ErrorMessage { get; set; }
}

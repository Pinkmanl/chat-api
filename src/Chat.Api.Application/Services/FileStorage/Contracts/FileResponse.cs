namespace Chat.Api.Application.Services.FileStorage.Contracts;

public record FileResponse
{
    public string Name { get; set; }
    public byte[] Data { get; set; }
    public string Mime { get; set; }
}
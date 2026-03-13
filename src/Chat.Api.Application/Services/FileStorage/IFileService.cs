using Chat.Api.Application.Services.FileStorage.Contracts;
using Chat.Api.Domain.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Chat.Api.Application.Services.FileStorage;

public interface IFileService
{
    Task<Result<string>> UploadFileAsync(IFormFile file);
    Task<Result<string[]>> UploadFilesArrayAsync(IFormFile[] files);
    Task<Result<FileResponse>> GetFileAsync(string path);
}

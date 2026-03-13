using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Minio;
using Minio.DataModel;
using Minio.DataModel.Args;
using Minio.ApiEndpoints;
using Chat.Api.Application.Services.FileStorage.Contracts;
using Chat.Api.Domain.Abstractions;

namespace Chat.Api.Application.Services.FileStorage;

public class MinioService : IFileService
{
    private readonly MinioClient _minioClient;
    private readonly string _bucketName;

    public MinioService(IConfiguration config)
    {
        var endpoint = config["Minio:Endpoint"];
        var accessKey = config["Minio:AccessKey"];
        var secretKey = config["Minio:SecretKey"];
        _bucketName = config["Minio:Bucket"] ?? "uploads";

        _minioClient = (MinioClient)new MinioClient()
            .WithEndpoint(endpoint)
            .WithCredentials(accessKey, secretKey)
            .WithSSL(false)
            .Build();
    }

    public async Task EnsureBucketExistsAsync()
    {
        bool found = await _minioClient.BucketExistsAsync(
            new BucketExistsArgs().WithBucket(_bucketName)
        );

        if (!found)
            await _minioClient.MakeBucketAsync(
                new MakeBucketArgs().WithBucket(_bucketName)
            );
    }

    public async Task<Result<string>> UploadFileAsync(IFormFile request)
    {
        await EnsureBucketExistsAsync();

        if (request == null || request.Length == 0)
            throw new ArgumentException("The file must not be empty..");

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(request.FileName)}";

        using var stream = request.OpenReadStream();
        var putObjectArgs = new PutObjectArgs()
            .WithBucket(_bucketName)
            .WithObject(fileName)
            .WithStreamData(stream)
            .WithObjectSize(stream.Length)
            .WithContentType(request.ContentType);

        var result = await _minioClient.PutObjectAsync(putObjectArgs);

        return fileName;
    }

    public async Task<Result<string[]>> UploadFilesArrayAsync(IFormFile[] files)
    {
        if (files == null || files.Length == 0)
            throw new ArgumentException("The file must not be empty..", "");

        await EnsureBucketExistsAsync();

        var uploadedFiles = new List<string>();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };

        foreach (var file in files)
        {
            if (file == null || file.Length == 0)
                continue;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
                continue;

            var fileName = $"{Guid.NewGuid()}{ext}";

            using var stream = file.OpenReadStream();

            var args = new PutObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(fileName)
                .WithStreamData(stream)
                .WithObjectSize(file.Length)
                .WithContentType(file.ContentType);

            await _minioClient.PutObjectAsync(args);

            uploadedFiles.Add(fileName);
        }

        return Result<string[]>.Success(uploadedFiles.ToArray());
    }

    public async Task<Result<FileResponse>> GetFileAsync(string path)
    {
        using var memoryStream = new MemoryStream();
        var args = new GetObjectArgs()
            .WithBucket(_bucketName)
            .WithObject(path)
            .WithCallbackStream((stream) => { stream.CopyTo(memoryStream); });

        var result = await _minioClient.GetObjectAsync(args);
        memoryStream.Position = 0;

        return new FileResponse
        {
            Name = path,
            Data = memoryStream.ToArray(),
            Mime = result.ContentType
        };
    }
}


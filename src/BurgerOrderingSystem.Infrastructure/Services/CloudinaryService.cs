using BurgerOrderingSystem.Application.Interfaces.Services;
using BurgerOrderingSystem.Infrastructure.Settings;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;

namespace BurgerOrderingSystem.Infrastructure.Services;

public class CloudinaryService(IOptions<CloudinarySettings> options) : ICloudinaryService
{
    private readonly Cloudinary _cloudinary = new(new Account(
        options.Value.CloudName,
        options.Value.ApiKey,
        options.Value.ApiSecret));

    private readonly CloudinarySettings _settings = options.Value;

    public async Task<string> UploadImageAsync(Stream stream, string fileName, CancellationToken cancellationToken = default)
    {
        var uploadParams = new ImageUploadParams
        {
            Folder = _settings.Folder,
            File = new FileDescription(fileName, stream),
            UseFilename = true,
            UniqueFilename = true,
            Overwrite = false
        };

        var result = await _cloudinary.UploadAsync(uploadParams, cancellationToken);
        if (result.Error is not null)
        {
            throw new InvalidOperationException($"Cloudinary upload failed: {result.Error.Message}");
        }

        return result.SecureUrl.ToString();
    }
}

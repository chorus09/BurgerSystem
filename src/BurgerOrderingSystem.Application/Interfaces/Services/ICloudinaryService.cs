namespace BurgerOrderingSystem.Application.Interfaces.Services;

public interface ICloudinaryService
{
    Task<string> UploadImageAsync(Stream stream, string fileName, CancellationToken cancellationToken = default);
}

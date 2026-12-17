using Microsoft.AspNetCore.Http;

namespace MaddysStore.Web.Services;

public interface IImageStorageService
{
    Task<string> SaveProductImageAsync(IFormFile file);
    Task DeleteProductImageAsync(string imageUrl);
}

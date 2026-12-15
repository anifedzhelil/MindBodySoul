using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using MindBodySoul.Services.Interface;
using System.Text.RegularExpressions;

namespace MindBodySoul.Services.Implementation
{
    public class ImageService : IImageService
    {
        private readonly Cloudinary _cloudinary;
        private readonly ILogger<ImageService> _logger;

        public ImageService(IConfiguration configuration, ILogger<ImageService> logger)
        {
            _logger = logger;

            var account = new Account(
                configuration["Cloudinary:CloudName"],
                configuration["Cloudinary:ApiKey"],
                configuration["Cloudinary:ApiSecret"]);

            _cloudinary = new Cloudinary(account);
        }

        public async Task<bool> DeleteImageAsync(string imageUrl)
        {
            var publicId = ExtractPublicId(imageUrl);
            if (publicId == null)
            {
                _logger.LogWarning("Could not extract public id from {ImageUrl}", imageUrl);
                return false;
            }

            try
            {
                var result = await _cloudinary.DestroyAsync(new DeletionParams(publicId));

                // "not found" means the image is already gone, so the goal is reached
                return result.Result == "ok" || result.Result == "not found";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete image {PublicId}", publicId);
                return false;
            }
        }

        // Extracts the Cloudinary public id (folder + file name, no version, no extension)
        private static string? ExtractPublicId(string imageUrl)
        {
            var match = Regex.Match(imageUrl, @"/upload/(?:v\d+/)?(?<id>.+)\.[^./]+$");
            return match.Success ? match.Groups["id"].Value : null;
        }
    }
}

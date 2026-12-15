namespace MindBodySoul.Services.Interface
{
    public interface IImageService
    {
        Task<bool> DeleteImageAsync(string imageUrl);
    }
}

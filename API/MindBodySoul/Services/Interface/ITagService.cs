using MindBodySoul.Models.DTO.Tag;
using MindBodySoul.Models.Enum;

namespace MindBodySoul.Services.Interface
{
    public interface ITagService
    {
        Task<OperationResult> CreateTagAsync(CreateTagRequestDto request);
        Task<OperationResult> UpdateTagAsync(Guid id, UpdateTagRequestDto request);
        Task<OperationResult> DeleteTagAsync(Guid id);
        Task<IEnumerable<TagDto>> GetTagsAsync();
        Task<TagDto?> GetTagAsync(Guid id);
        Task<IEnumerable<TagsWithArticleCountDto>> GetTagsWithArticleCountAsync();
    }
}

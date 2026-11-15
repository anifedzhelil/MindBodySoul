using MindBodySoul.Models.Domain;

namespace MindBodySoul.Repositories.Interface
{
    public interface ITagRepository
    {
        Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null);
        Task SaveChangesAsync();
        Task CreateAsync(Tag tag);
        Task<(bool isUpdated, Tag? Tag)> UpdateAsync(Tag tag);
        Task<bool> HasArticlesAsync(Guid id);
        Task DeleteAsync(Tag tag);
        Task<IEnumerable<Tag>> GetAllAsync();
        Task<Tag?> GetById(Guid id);
        Task<Tag?> GetByIdReadOnlyAsync(Guid id);
        Task<IEnumerable<(Tag Tag, int ArticleCount)>> GetTagsWithPublishedArticleCountAsync();
    }
}

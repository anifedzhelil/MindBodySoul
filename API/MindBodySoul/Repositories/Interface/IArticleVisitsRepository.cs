using MindBodySoul.Models.Domain;

namespace MindBodySoul.Repositories.Interface
{
    public interface IArticleVisitsRepository
    {
        Task<ArticleVisit> AddAsync(ArticleVisit articleVisits);
        Task<bool> ExistsAsync(Guid articleId, Guid userId);
    }
}

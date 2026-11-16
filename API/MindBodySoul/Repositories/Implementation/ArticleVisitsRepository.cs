using Microsoft.EntityFrameworkCore;
using MindBodySoul.Data;
using MindBodySoul.Models.Domain;
using MindBodySoul.Repositories.Interface;

namespace MindBodySoul.Repositories.Implementation
{
    public class ArticleVisitsRepository : IArticleVisitsRepository
    {
        private readonly ApplicationDbContext dbContext;

        public ArticleVisitsRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ArticleVisit> AddAsync(ArticleVisit articleVisits)
        {
            await dbContext.ArticleVisits.AddAsync(articleVisits);
            await dbContext.SaveChangesAsync();

            return articleVisits;
        }


        public async Task<bool> ExistsAsync(Guid articleId, Guid userId)
        {
            // Checks for an existing visit without loading the entity
            return await dbContext.ArticleVisits
                .AnyAsync(x => x.ArticleId == articleId && x.UserId == userId);
        }

    }
}

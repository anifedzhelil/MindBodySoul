using MindBodySoul.Models.Domain;
using MindBodySoul.Models.Enum;
using MindBodySoul.Repositories.Interface;
using MindBodySoul.Services.Interface;

namespace MindBodySoul.Services.Implementation
{
    public class ArticleVisitService : IArticleVisitService
    {
        private readonly IArticleRepository articleRepository;
        private readonly IArticleVisitsRepository articleVisitsRepository;

        public ArticleVisitService(IArticleRepository articleRepository,
            IArticleVisitsRepository articleVisitsRepository)
        {
            this.articleRepository = articleRepository;
            this.articleVisitsRepository = articleVisitsRepository;
        }

        public async Task<OperationResult> RegisterVisitAsync(Guid articleId, Guid? userId)
        {
            if (!await articleRepository.ExistsAsync(articleId))
            {
                return OperationResult.NotFound;
            }

            var isUniqueVisit = false;

            // Unique visits are tracked only for logged-in users; anonymous visits count toward the total only
            if (userId != null)
            {
                var hasVisited = await articleVisitsRepository.ExistsAsync(articleId, userId.Value);

                if (!hasVisited)
                {
                    var articleVisit = new ArticleVisit
                    {
                        ArticleId = articleId,
                        UserId = userId.Value,
                        VisitDate = DateTime.UtcNow
                    };

                    await articleVisitsRepository.AddAsync(articleVisit);
                    isUniqueVisit = true;
                }
            }

            await articleRepository.IncrementVisitCountsAsync(articleId, isUniqueVisit);

            return OperationResult.Success;
        }
    }
}

using Microsoft.EntityFrameworkCore;
using MindBodySoul.Data;
using MindBodySoul.Models.Domain;
using MindBodySoul.Repositories.Interface;

namespace MindBodySoul.Repositories.Implementation
{
    public class TagRepository : ITagRepository
    {
        private readonly ApplicationDbContext dbContext;
        public TagRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null)
        {
            // Case-insensitive check; excludeId skips the tag being edited
            return await dbContext.Tags.AnyAsync(t =>
                t.Name.ToLower() == name.ToLower() &&
                (excludeId == null || t.Id != excludeId));
        }

        public async Task SaveChangesAsync()
        {
            await dbContext.SaveChangesAsync();
        }

        public async Task CreateAsync(Tag tag)
        {
            await dbContext.Tags.AddAsync(tag);
            await dbContext.SaveChangesAsync();
        }
        public async Task<bool> HasArticlesAsync(Guid id)
        {
            // Checks for related articles without loading them
            return await dbContext.Tags.AnyAsync(t =>
                t.Id == id && t.ArticleTags != null && t.ArticleTags.Any());
        }

        public async Task DeleteAsync(Tag tag)
        {
            dbContext.Tags.Remove(tag);
            await dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Tag>> GetAllAsync()
        {
            return await dbContext.Tags.AsNoTracking().ToListAsync();
        }

        public async Task<Tag?> GetByIdReadOnlyAsync(Guid id)
        {
            return await dbContext.Tags.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<(Tag Tag, int ArticleCount)>> GetTagsWithPublishedArticleCountAsync()
        {
            // Count is computed in SQL; only published, non-archived articles are counted (for readers)
            var result = await dbContext.Tags
                .AsNoTracking()
                .Select(t => new
                {
                    Tag = t,
                    ArticleCount = t.ArticleTags!
                        .Count(at => at.Article!.IsPublished && !at.Article.IsArchived)
                })
                .Where(x => x.ArticleCount > 0)
                .ToListAsync();

            // Tuples cannot be used inside EF expression trees, so convert after the query
            return result.Select(x => (x.Tag, x.ArticleCount)).ToList();
        }

        public async Task<Tag?> GetByIdAsync(Guid id)
        {
            return await dbContext.Tags.FirstOrDefaultAsync(t => t.Id == id);
        }

    }
}

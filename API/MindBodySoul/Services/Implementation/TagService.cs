using MindBodySoul.Models.Domain;
using MindBodySoul.Models.DTO.Tag;
using MindBodySoul.Models.Enum;
using MindBodySoul.Repositories.Interface;
using MindBodySoul.Services.Interface;

namespace MindBodySoul.Services.Implementation
{
    public class TagService : ITagService
    {
        private readonly ITagRepository tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            this.tagRepository = tagRepository;
        }

        private TagDto GetTag(Tag tag)
        {
            var tagDto = new TagDto
            {
                Id = tag.Id,
                Name = tag.Name
            };

            return tagDto;
        }

        public async Task<OperationResult> CreateTagAsync(CreateTagRequestDto request)
        {
            // Normalize the name so " Yoga " and "Yoga" are treated as the same tag
            var name = request.Name.Trim();

            if (await tagRepository.ExistsByNameAsync(name, null))
            {
                // Tag names must be unique (case-insensitive)
                return OperationResult.Conflict;
            }

            var tag = new Tag
            {
                Name = name
            };

            await tagRepository.CreateAsync(tag);

            return OperationResult.Success;
        }
        public async Task<OperationResult> UpdateTagAsync(Guid id, UpdateTagRequestDto request)
        {
            var existingTag = await tagRepository.GetByIdAsync(id);

            if (existingTag == null)
            {
                return OperationResult.NotFound;
            }

            var name = request.Name.Trim();

            if (await tagRepository.ExistsByNameAsync(name, id))
            {
                // Another tag already uses this name
                return OperationResult.Conflict;
            }

            existingTag.Name = name;

            await tagRepository.SaveChangesAsync();

            return OperationResult.Success;
        }

        public async Task<OperationResult> DeleteTagAsync(Guid id)
        {
            var existingTag = await tagRepository.GetByIdAsync(id);

            if (existingTag == null)
            {
                return OperationResult.NotFound;
            }

            if (await tagRepository.HasArticlesAsync(id))
            {
                // A tag that is used by articles cannot be deleted
                return OperationResult.Conflict;
            }

            await tagRepository.DeleteAsync(existingTag);

            return OperationResult.Success;
        }

        public async Task<IEnumerable<TagDto>> GetTagsAsync()
        {
            var tags = await tagRepository.GetAllAsync();

            return tags.Select(GetTag).ToList();
        }

        public async Task<TagDto?> GetTagAsync(Guid id)
        {
            var tag = await tagRepository.GetByIdReadOnlyAsync(id);

            if (tag == null)
            {
                return null;
            }

            return GetTag(tag);
        }

        public async Task<IEnumerable<TagsWithArticleCountDto>> GetTagsWithArticleCountAsync()
        {
            var tags = await tagRepository.GetTagsWithPublishedArticleCountAsync();

            return tags.Select(t => new TagsWithArticleCountDto
            {
                Id = t.Tag.Id,
                Name = t.Tag.Name,
                ArticleCount = t.ArticleCount
            }).ToList();
        }       
    }
}

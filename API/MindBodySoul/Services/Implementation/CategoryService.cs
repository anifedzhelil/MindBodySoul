
using MindBodySoul.Models.Domain;
using MindBodySoul.Models.DTO.Category;
using MindBodySoul.Models.Enum;
using MindBodySoul.Repositories.Interface;
using MindBodySoul.Services.Interface;

namespace MindBodySoul.Services.Implementation
{
    public class CategoryService: ICategoryService
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly IImageService imageService;

        public CategoryService(ICategoryRepository categoryRepository, IImageService imageService)
        {
            this.categoryRepository = categoryRepository;
            this.imageService = imageService;
        }

        private CategoryDto GetCategory(Category category)
        {
            var categoryDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                UrlHandle = category.UrlHandle,
                Image = category.Image
            };

            return categoryDto;
        }
        public async Task<OperationResult> CreateCategoryAsync(CreateCategoryRequestDto reqest)
        {
            var isCategoryExists = await categoryRepository.UrlHandleExistsAsync(null, reqest.UrlHandle);
            if (isCategoryExists)
            {
                return OperationResult.UrlHandleConflict;
            }

            isCategoryExists = await categoryRepository.NameExistsAsync(null, reqest.Name);
            if (isCategoryExists)
            {
                return OperationResult.NameConflict;
            }

            var category = new Category
            {
                Name = reqest.Name,
                UrlHandle = reqest.UrlHandle,
                Image = reqest.Image
            };

            await categoryRepository.CreateAsync(category);

            return OperationResult.Success;
        }

        public async Task<CategoryDto?> GetCategoryAsync( Guid id)
        {
            var category = await categoryRepository.GetById(id);

            if (category == null)
            {
                return null;
            }

            var response = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                UrlHandle = category.UrlHandle,
                Image = category.Image

            };

            return response;
        }

        public async Task<IEnumerable<CategoryDto>>  GetCategorisAsync()
        {
            var categories = await categoryRepository.GetAllAsync();

            return categories.Select(GetCategory).ToList();
        }

        public async Task<IEnumerable<CategoryDto>> GetPublishedCategoriesAsync()
        {
            var categories = await categoryRepository.GetAllWithPublishedArticlesAsync();

            return categories.Select(GetCategory).ToList();
        }

        public async Task<OperationResult> UpdateCategoryAsync(Guid id, UpdateCategoryRequestDto request)
        {
            var existingCategory = await categoryRepository.GetById(id);

            if (existingCategory == null)
            {
                return OperationResult.NotFound;
            }

            var isCategoryExists = await categoryRepository.UrlHandleExistsAsync(id, request.UrlHandle);
            if (isCategoryExists)
            {
                return OperationResult.UrlHandleConflict;
            }

            isCategoryExists = await categoryRepository.NameExistsAsync(id, request.Name);
            if (isCategoryExists)
            {
                return OperationResult.NameConflict;
            }

            var oldImage = "";
            existingCategory.Name = request.Name;
            existingCategory.UrlHandle = request.UrlHandle;
            if (existingCategory.Image != request.Image)
            { 
                oldImage = existingCategory.Image;
            }
            existingCategory.Image = request.Image;

            await categoryRepository.SaveChangesAsync();
            if (oldImage.Trim() != "")
            {
                await imageService.DeleteImageAsync(oldImage);
            }
            return OperationResult.Success;
        }

        // Returns NotFound if the category does not exist.
        // Returns BadRequest if the category has subcategories (repository does not delete it).
        // Returns Success if the category was deleted.
        public async Task<OperationResult> DeleteCategoryAsync(Guid id)
        {
            var existingCategory = await categoryRepository.DeleteAsync(id);

            if (existingCategory is null)
            {
                return OperationResult.NotFound;
            }

            if (existingCategory.SubCategories != null && existingCategory.SubCategories.Any())
            {
                return OperationResult.BadRequest;
            }

            await imageService.DeleteImageAsync(existingCategory.Image);

            return OperationResult.Success;
        }
    }
}
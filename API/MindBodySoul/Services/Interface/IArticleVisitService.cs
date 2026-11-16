using MindBodySoul.Models.Enum;

namespace MindBodySoul.Services.Interface
{
    public interface IArticleVisitService
    {
        Task<OperationResult> RegisterVisitAsync(Guid articleId, Guid? userId);
    }
}

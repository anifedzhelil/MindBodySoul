using Microsoft.AspNetCore.Mvc;
using MindBodySoul.Models.Domain;
using MindBodySoul.Models.Enum;
using MindBodySoul.Repositories.Interface;
using MindBodySoul.Services.Implementation;
using MindBodySoul.Services.Interface;
using System.Security.Claims;

namespace MindBodySoul.Controllers
{
    [Route("api/articlevisits")]
    [ApiController]
    public class ArticleVisitsController : ControllerBase
    {
        private readonly IArticleVisitService articleVisitService;
        public ArticleVisitsController(IArticleVisitService articleVisitService)
        {
            this.articleVisitService = articleVisitService;
        }

        [HttpPost]
        [Route("register/{articleId:Guid}")]
        public async Task<IActionResult> RegisterVisit([FromRoute] Guid articleId)
        {
            // Anonymous users have no NameIdentifier claim, so userId stays null
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Guid? userId = Guid.TryParse(userIdString, out var parsedId) ? parsedId : null;

            var result = await articleVisitService.RegisterVisitAsync(articleId, userId);

            if (result == OperationResult.NotFound)
            {
                return NotFound();
            }

            return Ok();
        }

    }
}

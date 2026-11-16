using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MindBodySoul.Models.DTO.Tag;
using MindBodySoul.Models.Enum;
using MindBodySoul.Services.Interface;

namespace MindBodySoul.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly ITagService tagService;

        public TagsController(ITagService tagService)
        {
            this.tagService = tagService;
        }

        [HttpPost]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> CreateTag([FromBody] CreateTagRequestDto request)
        {
            var result = await tagService.CreateTagAsync(request);

            if (result == OperationResult.Conflict)
            {
                return Conflict($"Тагът '{request.Name.Trim()}' съществува!");
            }

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTags()
        {
            var response = await tagService.GetTagsAsync();
            return Ok(response);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetTagById([FromRoute] Guid id)
        {
            var response = await tagService.GetTagAsync(id);

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpGet("with-count")]
        public async Task<IActionResult> GetTagsWithArticleCount()
        {
            var response = await tagService.GetTagsWithArticleCountAsync();
            return Ok(response);
        }

        [HttpPut]
        [Authorize(Roles = "Writer")]
        [Route("{id:Guid}")]
        public async Task<IActionResult> EditTag([FromRoute] Guid id, [FromBody] UpdateTagRequestDto request)
        {
            var result = await tagService.UpdateTagAsync(id, request);

            if (result == OperationResult.NotFound)
            {
                return NotFound();
            }

            if (result == OperationResult.Conflict)
            {
                return Conflict($"Тагът '{request.Name.Trim()}' съществува!");
            }

            return Ok();
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> DeleteTag([FromRoute] Guid id)
        {
            var result = await tagService.DeleteTagAsync(id);

            if (result == OperationResult.NotFound)
            {
                return NotFound();
            }

            if (result == OperationResult.Conflict)
            {
                return Conflict("Тагът не може да бъде изтрит. Съществуват статии с този таг.");
            }

            return Ok();
        }

    }
}

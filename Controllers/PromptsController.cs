using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ODC.Helpers.Extensions;

namespace Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PromptsController : ControllerBase
    {
        private readonly IPromptService _promptService;

        public PromptsController(IPromptService promptService)
        {
            _promptService = promptService;
        }

        /// <summary>
        /// Prompt bilgilerini kaydeder veya günceller.
        /// </summary>
        /// <param name="promptDto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<PromptDto>> SavePromptAsync(PromptDto promptDto)
        {
            try
            {
                var prompt = await _promptService.SaveOrUpdatePromptAsync(promptDto);
                return Ok(prompt);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Prompt bilgisini getirir.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<PromptDto>> GetPromptAsync()
        {
            try
            {
                var prompt = await _promptService.GetPromptAsync();
                return Ok(prompt);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
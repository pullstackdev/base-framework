using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ODC.Helpers.Extensions;
using ODC.Helpers.Methods;
using ODC.Models;
using ODC.Services;

namespace ODC.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class SuperAdminController : ControllerBase
    {
        private readonly IEkgReportService _ekgReportService;
        private readonly IUserService _userService;

        public SuperAdminController(IEkgReportService ekgReportService, IUserService userService)
        {
            _ekgReportService = ekgReportService;
            _userService = userService; 
        }
        /// <summary>
        /// Tüm Raporları listeler. (Buradan raport sayısıda çıkar)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<EkgReport>>> GetReports()
        {
            var reports = await _ekgReportService.GetAllReportsAsync();
            return Ok(reports);
        }
        /// <summary>
        /// Tüm kullanıcıların listesini getirir. (Buradan kullanıcı sayısıda çıkar)
        /// </summary>
        /// <returns></returns>
        [HttpPost("usersforsuperadmin")]
        public async Task<IActionResult> GetUsersAsync()
        {
            var result = await _userService.GetUsersAsync();
            return Ok(result);
        }
        /// <summary>
        /// Kullanıcının rapor sayısını günceller.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="reportcount"></param>
        /// <returns></returns>
        [HttpPut("sla")]
        public async Task<IActionResult> UpdateReportCountAsync([FromQuery] int userId, [FromQuery] int reportcount)
        {
            try
            {
                var user = await _userService.UpdateReportCountAsync(userId, reportcount);
                return Ok(user);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Tüm Kullanıcıların rapor sayısını tek seviyeye günceller.
        /// </summary>
        /// <param name="reportcount"></param>
        /// <returns></returns>
        [HttpPut("all-sla")]
        public async Task<IActionResult> UpdateAllReportCountAsync([FromQuery] int reportcount)
        {
            try
            {
                await _userService.UpdateAllReportCountAsync(reportcount);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

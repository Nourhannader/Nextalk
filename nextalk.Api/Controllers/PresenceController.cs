using nextalk.Core.Common;
using nextalk.Core.DTOs.User;
using nextalk.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace nextalk.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PresenceController(IPresenceService presenceService) : ControllerBase
    {
        [HttpGet("{userId:guid}")]
        public async Task<IActionResult> GetPresence(Guid userId)
        {
            var presence = await presenceService.GetPresenceAsync(userId);

            return Ok(ApiResponse<UserPresenceDto>.Ok(presence));
        }
    }
}

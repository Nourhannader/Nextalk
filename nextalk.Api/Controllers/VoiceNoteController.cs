using nextalk.Core.DTOs.Messages;
using nextalk.Core.DTOs;
using nextalk.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using nextalk.Core.Common;

namespace nextalk.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VoiceNoteController(IVoiceNoteService voiceNoteService) : ControllerBase
    {
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<MessageDto>>Send([FromForm] SendVoiceNoteDto dto)
        {
            var userId = User.GetUserId();

            var result = await voiceNoteService.SendAsync(dto,userId);

            return Ok(ApiResponse<MessageDto>.Ok(result, "Send successfully."));
        }
    }
}

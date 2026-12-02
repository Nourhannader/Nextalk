using nextalk.Api.Extensions;
using nextalk.Core.DTOs.Messages;
using nextalk.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace nextalk.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MessageReactionsController(IMessageReactionService reactionService,ICurrentUser currentUser) : ControllerBase
    {
        [HttpGet("{messageId:guid}")]
        public async Task<ActionResult<List<MessageReactionDto>>> GetReactions(Guid messageId)
        {
            var userId = currentUser.UserId;

            var result = await reactionService.GetByMessageIdAsync(userId, messageId);

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ReactionResultDto>> ToggleReaction([FromBody] AddReactionDto dto)
        {
            var userId = currentUser.UserId;

            var result = await reactionService.ToggleReactionAsync(userId, dto);

            return Ok(result);
        }

    }
}

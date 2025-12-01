using Lab6.Data;
using Lab6.Models;
using Lab6.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly ChatDbContext _chatDbContext;

        public MessageController(ChatDbContext chatDbContext)
        {
            _chatDbContext = chatDbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MessageDTO>>> GetMessages(
            [FromQuery] string? roomName,
            [FromQuery] string? username,
            [FromQuery] MessageType? messageType)
        {
            IQueryable<Message> query = _chatDbContext.Messages.AsQueryable();

            if (messageType.HasValue)
            {
                query = query.Where(m => m.MessageType == messageType.Value);
            }

            if (!string.IsNullOrWhiteSpace(roomName)) 
            {
                query = query.Where(m => m.RoomName == roomName);
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                string prefix = username.Trim() + ":";
                query = query.Where(m => m.MessageBody.StartsWith(prefix));
            }

            var message = await query
                .OrderBy(m => m.CreatedAt)
                .Take(200)
                .Select(m => new MessageDTO
                {
                    Id = m.Id,
                    RoomName = m.RoomName,
                    MessageBody = m.MessageBody,
                    MessageType = (byte)m.MessageType,
                    CreatedAt = m.CreatedAt
                })
                .ToListAsync();
            return Ok(message);
        }
    }
}

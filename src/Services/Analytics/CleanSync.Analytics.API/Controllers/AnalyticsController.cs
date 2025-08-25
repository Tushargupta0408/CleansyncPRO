using CleanSync.Analytics.Application.DTOs;
using CleanSync.Analytics.Application.Services;
using CleanSync.Analytics.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CleanSync.Analytics.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly MessageService _messageService;

        public MessagesController(MessageService messageService)
        {
            _messageService = messageService;
        }

        // ====== CONTACT ======

        // POST: api/messages/contact
        [HttpPost("contact")]
        public async Task<ActionResult<ContactMessage>> CreateContactMessage([FromBody] ContactMessageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _messageService.AddContactMessageAsync(dto);
            return Ok("Message sent successfully"); // returning the saved entity
        }

        // GET: api/messages/contact
        [HttpGet("contact")]
        public async Task<ActionResult<List<ContactMessage>>> GetAllContactMessages()
        {
            var messages = await _messageService.GetAllContactMessagesAsync();
            return Ok(messages);
        }

        // ====== FEEDBACK ======

        // POST: api/messages/feedback
        [HttpPost("feedback")]
        public async Task<ActionResult<Feedback>> CreateFeedback([FromBody] FeedbackDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _messageService.AddFeedbackAsync(dto);
            return Ok("Thankyou for your feedback. Your Feedback is recieved"); // returning the saved entity
        }

        // GET: api/messages/feedback
        [HttpGet("feedback")]
        public async Task<ActionResult<List<Feedback>>> GetAllFeedbacks()
        {
            var feedbacks = await _messageService.GetAllFeedbacksAsync();
            return Ok(feedbacks);
        }
    }
}

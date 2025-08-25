using CleanSync.Analytics.Application.DTOs;
using CleanSync.Analytics.Domain.Entities;
using CleanSync.Analytics.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanSync.Analytics.Application.Services
{
    public class MessageService
    {
        private readonly AnalyticsDbContext _context;

        public MessageService(AnalyticsDbContext context)
        {
            _context = context;
        }

        // -------- Feedback --------
        public async Task<Feedback> AddFeedbackAsync(FeedbackDto dto)
        {
            var entity = new Feedback
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Rating = dto.Rating,
                Message = dto.Message,
                Role = dto.Role               
            };

            _context.Feedbacks.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<List<Feedback>> GetAllFeedbacksAsync()
        {
            return await _context.Feedbacks
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        // -------- Contact Message --------
        public async Task<ContactMessage> AddContactMessageAsync(ContactMessageDto dto)
        {
            var entity = new ContactMessage
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Message = dto.Message,
                Role = dto.Role               
            };

            _context.ContactMessages.Add(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<List<ContactMessage>> GetAllContactMessagesAsync()
        {
            return await _context.ContactMessages
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }
    }
}

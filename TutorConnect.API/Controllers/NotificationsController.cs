using Microsoft.AspNetCore.Authorization;
﻿using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TutorConnect.API.Data;
using TutorConnect.API.DTOs;
using TutorConnect.API.Models;

namespace TutorConnect.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotificationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Notifications/user/5
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<NotificationReturnDto>>> GetUserNotifications(int userId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.User_ID == userId)
                .OrderByDescending(n => n.Date_Sent) // Newest first!
                .Select(n => new NotificationReturnDto
                {
                    Notification_ID = n.Notification_ID,
                    Message = n.Message,
                    Date_Sent = n.Date_Sent,
                    Is_Read = n.Is_Read
                })
                .ToListAsync();

            return Ok(notifications);
        }

        // PUT: api/Notifications/5/read (Marks an alert as read)
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null) return NotFound("Notification not found.");

            notification.Is_Read = true;
            await _context.SaveChangesAsync();

            return Ok("Notification marked as read.");
        }
    }
}
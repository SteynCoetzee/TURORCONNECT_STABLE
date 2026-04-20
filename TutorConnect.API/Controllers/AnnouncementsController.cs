using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TutorConnect.API.Data;
using TutorConnect.API.DTOs;
using TutorConnect.API.Models;

namespace TutorConnect.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class AnnouncementsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AnnouncementsController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Announcement>>> GetAnnouncements()
            => await _context.Announcements.OrderByDescending(a => a.Date_Posted).ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Announcement>> GetAnnouncement(int id)
        {
            var announcement = await _context.Announcements.FindAsync(id);
            if (announcement == null) return NotFound();
            return announcement;
        }

        [HttpPost]
        public async Task<ActionResult> CreateAnnouncement(AnnouncementCreateDto request)
        {
            var announcement = new Announcement
            {
                Announcement_Name = request.Announcement_Name,
                Announcement_Details = request.Announcement_Details,
                Announcement_Type = request.Announcement_Type,
                Date_Posted = DateTime.UtcNow,
                Tutor_ID = request.Tutor_ID,
                Admin_ID = request.Admin_ID,
                Module_Code = request.Module_Code
            };
            _context.Announcements.Add(announcement);
            await _context.SaveChangesAsync();
            return Ok("Announcement created.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAnnouncement(int id, AnnouncementUpdateDto request)
        {
            var announcement = await _context.Announcements.FindAsync(id);
            if (announcement == null) return NotFound("Announcement not found.");

            announcement.Announcement_Name = request.Announcement_Name;
            announcement.Announcement_Details = request.Announcement_Details;
            announcement.Announcement_Type = request.Announcement_Type;
            announcement.Module_Code = request.Module_Code;

            await _context.SaveChangesAsync();
            return Ok("Announcement updated.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnnouncement(int id)
        {
            var announcement = await _context.Announcements.FindAsync(id);
            if (announcement == null) return NotFound();
            _context.Announcements.Remove(announcement);
            await _context.SaveChangesAsync();
            return Ok("Announcement deleted.");
        }
    }
}

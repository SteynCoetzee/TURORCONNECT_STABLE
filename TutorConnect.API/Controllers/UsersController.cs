using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TutorConnect.API.Data;
using TutorConnect.API.DTOs;

namespace TutorConnect.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UsersController(AppDbContext context) { _context = context; }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserProfileDto>> GetUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.User_Role)
                .FirstOrDefaultAsync(u => u.User_ID == id);

            if (user == null) return NotFound("User not found.");

            return Ok(new UserProfileDto
            {
                User_ID = user.User_ID,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Phone = user.Phone,
                Address = user.Address,
                Bio = user.Bio,
                User_Role_ID = user.User_Role_ID,
                RoleName = user.User_Role?.User_Role_Name
            });
        }

        // PUT: api/Users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UserProfileUpdateDto request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound("User not found.");

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Phone = request.Phone;
            user.Address = request.Address;
            user.Bio = request.Bio;

            await _context.SaveChangesAsync();
            return Ok("Profile updated successfully.");
        }

        // GET: api/Users (Admin only - list all users)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserProfileDto>>> GetAllUsers()
        {
            var users = await _context.Users
                .Include(u => u.User_Role)
                .Select(u => new UserProfileDto
                {
                    User_ID = u.User_ID,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Phone = u.Phone,
                    Address = u.Address,
                    Bio = u.Bio,
                    User_Role_ID = u.User_Role_ID,
                    RoleName = u.User_Role != null ? u.User_Role.User_Role_Name : null
                })
                .ToListAsync();

            return Ok(users);
        }

        // PUT: api/Users/{id}/role (Admin only - change user role)
        [HttpPut("{id}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChangeUserRole(int id, [FromBody] ChangeRoleDto request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound("User not found.");

            var roleExists = await _context.User_Roles.AnyAsync(r => r.User_Role_ID == request.RoleId);
            if (!roleExists) return BadRequest("Invalid role ID.");

            user.User_Role_ID = request.RoleId;
            await _context.SaveChangesAsync();
            return Ok("User role updated successfully.");
        }

        // DELETE: api/Users/{id} (1.4 Delete user profile)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound("User not found.");

            // Remove all related records first to avoid FK constraint violations
            var bookings = _context.Bookings.Where(b => b.Student_ID == id);
            _context.Bookings.RemoveRange(bookings);

            var slots = _context.Booking_Slots.Where(s => s.Tutor_ID == id);
            // Delete bookings referencing those slots too
            var slotIds = slots.Select(s => s.Booking_Slot_ID).ToList();
            var slotBookings = _context.Bookings.Where(b => slotIds.Contains(b.Booking_Slot_ID));
            _context.Bookings.RemoveRange(slotBookings);
            _context.Booking_Slots.RemoveRange(slots);

            var logHours = _context.Log_Hours.Where(l => l.Tutor_ID == id);
            _context.Log_Hours.RemoveRange(logHours);

            var announcements = _context.Announcements.Where(a => a.Tutor_ID == id || a.Admin_ID == id);
            _context.Announcements.RemoveRange(announcements);

            var testimonials = _context.Testimonials.Where(t => t.Student_ID == id);
            _context.Testimonials.RemoveRange(testimonials);

            var notifications = _context.Notifications.Where(n => n.User_ID == id);
            _context.Notifications.RemoveRange(notifications);

            var studentQuizzes = _context.Student_Quizzes.Where(q => q.Student_ID == id);
            _context.Student_Quizzes.RemoveRange(studentQuizzes);

            var sessionAttendances = _context.Session_Attendances.Where(a => a.Student_ID == id);
            _context.Session_Attendances.RemoveRange(sessionAttendances);

            var groupAllocations = _context.Student_Group_Allocations.Where(g => g.Student_ID == id);
            _context.Student_Group_Allocations.RemoveRange(groupAllocations);

            try
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return Ok("User deleted successfully.");
            }
            catch (DbUpdateException)
            {
                return Conflict("Cannot delete this user because they have associated records that could not be removed automatically.");
            }
        }
    }
}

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
    public class EnrollmentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EnrollmentController(AppDbContext context) { _context = context; }

        // POST: api/enrollment/enroll
        /// <summary>
        /// Enroll a student in a module
        /// </summary>
        [HttpPost("enroll")]
        public async Task<IActionResult> EnrollInModule([FromBody] EnrollmentCreateDto request)
        {
            if (string.IsNullOrEmpty(request.Module_Code))
                return BadRequest("Module code is required.");

            // Check if student exists
            var student = await _context.Users.FindAsync(request.Student_ID);
            if (student == null)
                return NotFound("Student not found.");

            // Check if module exists
            var module = await _context.Modules.FindAsync(request.Module_Code);
            if (module == null)
                return NotFound("Module not found.");

            // Check if already enrolled
            var existingEnrollment = await _context.Student_Modules
                .FirstOrDefaultAsync(sm => sm.Student_ID == request.Student_ID 
                    && sm.Module_Code == request.Module_Code 
                    && sm.IsActive);
            
            if (existingEnrollment != null)
                return BadRequest("Student is already enrolled in this module.");

            // Create enrollment
            var enrollment = new Student_Module
            {
                Student_ID = request.Student_ID,
                Module_Code = request.Module_Code,
                Enrollment_Date = DateTime.UtcNow,
                IsActive = true
            };

            _context.Student_Modules.Add(enrollment);

            // Send notification to admin
            var notification = new Notification
            {
                User_ID = 1, // Admin user (assuming ID 1 is admin)
                Message = $"Student {student.FirstName} {student.LastName} enrolled in module {request.Module_Code}",
                Date_Sent = DateTime.UtcNow,
                Is_Read = false
            };
            _context.Notifications.Add(notification);

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { message = "Successfully enrolled in module.", enrollmentId = enrollment.Enrollment_ID });
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, "Failed to enroll in module.");
            }
        }

        // DELETE: api/enrollment/unenroll/{moduleCode}
        /// <summary>
        /// Unenroll a student from a module
        /// </summary>
        [HttpDelete("unenroll/{moduleCode}")]
        public async Task<IActionResult> UnenrollFromModule(int studentId, string moduleCode, [FromBody] EnrollmentUnenrollDto? request)
        {
            var enrollment = await _context.Student_Modules
                .FirstOrDefaultAsync(sm => sm.Student_ID == studentId
                    && sm.Module_Code == moduleCode
                    && sm.IsActive);

            if (enrollment == null)
                return NotFound("Enrollment not found.");

            // Mark as inactive (soft delete)
            enrollment.IsActive = false;
            enrollment.Unenroll_Date = DateTime.UtcNow;
            enrollment.Unenroll_Reason = request?.Unenroll_Reason;

            try
            {
                await _context.SaveChangesAsync();
                return Ok("Successfully unenrolled from module.");
            }
            catch (DbUpdateException)
            {
                return StatusCode(500, "Failed to unenroll from module.");
            }
        }

        // GET: api/enrollment/student/{studentId}
        /// <summary>
        /// Get all enrolled modules for a student
        /// </summary>
        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<List<EnrollmentViewDto>>> GetStudentModules(int studentId)
        {
            var enrollments = await _context.Student_Modules
                .Where(sm => sm.Student_ID == studentId && sm.IsActive)
                .Include(sm => sm.Module)
                .Select(sm => new EnrollmentViewDto
                {
                    Enrollment_ID = sm.Enrollment_ID,
                    Student_ID = sm.Student_ID,
                    Module_Code = sm.Module_Code,
                    Module_Name = sm.Module != null ? sm.Module.Module_Name : string.Empty,
                    Enrollment_Date = sm.Enrollment_Date,
                    IsActive = sm.IsActive
                })
                .ToListAsync();

            return Ok(enrollments);
        }

        // GET: api/enrollment/module/{moduleCode}
        /// <summary>
        /// Get all enrolled students for a module
        /// </summary>
        [HttpGet("module/{moduleCode}")]
        [Authorize(Roles = "Admin,Tutor")]
        public async Task<ActionResult<List<EnrollmentViewDto>>> GetModuleStudents(string moduleCode)
        {
            var enrollments = await _context.Student_Modules
                .Where(sm => sm.Module_Code == moduleCode && sm.IsActive)
                .Include(sm => sm.Student)
                .Select(sm => new EnrollmentViewDto
                {
                    Enrollment_ID = sm.Enrollment_ID,
                    Student_ID = sm.Student_ID,
                    Module_Code = sm.Module_Code,
                    Module_Name = moduleCode,
                    Enrollment_Date = sm.Enrollment_Date,
                    IsActive = sm.IsActive
                })
                .ToListAsync();

            return Ok(enrollments);
        }

        // GET: api/enrollment/check/{studentId}/{moduleCode}
        /// <summary>
        /// Check if a student is enrolled in a module
        /// </summary>
        [HttpGet("check/{studentId}/{moduleCode}")]
        public async Task<IActionResult> CheckEnrollment(int studentId, string moduleCode)
        {
            var enrollment = await _context.Student_Modules
                .FirstOrDefaultAsync(sm => sm.Student_ID == studentId 
                    && sm.Module_Code == moduleCode 
                    && sm.IsActive);

            return Ok(new { isEnrolled = enrollment != null });
        }
    }
}

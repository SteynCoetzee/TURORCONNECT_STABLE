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
    public class TutorModuleController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TutorModuleController(AppDbContext context) { _context = context; }

        // GET: api/TutorModule/tutor/{tutorId}
        [HttpGet("tutor/{tutorId}")]
        public async Task<ActionResult<List<TutorModuleViewDto>>> GetModulesForTutor(int tutorId)
        {
            var assignments = await _context.Tutor_Modules
                .Where(tm => tm.Tutor_ID == tutorId && tm.IsActive)
                .Include(tm => tm.Module)
                .Select(tm => new TutorModuleViewDto
                {
                    Tutor_Module_ID = tm.Tutor_Module_ID,
                    Tutor_ID = tm.Tutor_ID,
                    Tutor_Name = string.Empty,
                    Module_Code = tm.Module_Code,
                    Module_Name = tm.Module != null ? tm.Module.Module_Name : string.Empty,
                    Assigned_Date = tm.Assigned_Date,
                    IsActive = tm.IsActive
                })
                .ToListAsync();

            return Ok(assignments);
        }

        // GET: api/TutorModule/module/{moduleCode}
        [HttpGet("module/{moduleCode}")]
        [Authorize(Roles = "Admin,Tutor")]
        public async Task<ActionResult<List<TutorModuleViewDto>>> GetTutorsForModule(string moduleCode)
        {
            var assignments = await _context.Tutor_Modules
                .Where(tm => tm.Module_Code == moduleCode && tm.IsActive)
                .Include(tm => tm.Tutor)
                .Include(tm => tm.Module)
                .Select(tm => new TutorModuleViewDto
                {
                    Tutor_Module_ID = tm.Tutor_Module_ID,
                    Tutor_ID = tm.Tutor_ID,
                    Tutor_Name = tm.Tutor != null
                        ? tm.Tutor.FirstName + " " + tm.Tutor.LastName
                        : string.Empty,
                    Module_Code = tm.Module_Code,
                    Module_Name = tm.Module != null ? tm.Module.Module_Name : string.Empty,
                    Assigned_Date = tm.Assigned_Date,
                    IsActive = tm.IsActive
                })
                .ToListAsync();

            return Ok(assignments);
        }

        // GET: api/TutorModule/check/{tutorId}/{moduleCode}
        [HttpGet("check/{tutorId}/{moduleCode}")]
        public async Task<IActionResult> CheckAssignment(int tutorId, string moduleCode)
        {
            var assignment = await _context.Tutor_Modules
                .FirstOrDefaultAsync(tm => tm.Tutor_ID == tutorId
                    && tm.Module_Code == moduleCode
                    && tm.IsActive);

            return Ok(new { isAssigned = assignment != null });
        }

        // POST: api/TutorModule/assign
        [HttpPost("assign")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignTutorToModule([FromBody] TutorModuleAssignDto request)
        {
            var tutor = await _context.Users.FindAsync(request.Tutor_ID);
            if (tutor == null)
                return NotFound("Tutor not found.");

            var module = await _context.Modules.FindAsync(request.Module_Code);
            if (module == null)
                return NotFound("Module not found.");

            var existing = await _context.Tutor_Modules
                .FirstOrDefaultAsync(tm => tm.Tutor_ID == request.Tutor_ID
                    && tm.Module_Code == request.Module_Code
                    && tm.IsActive);

            if (existing != null)
                return BadRequest("Tutor is already assigned to this module.");

            var assignment = new Tutor_Module
            {
                Tutor_ID = request.Tutor_ID,
                Module_Code = request.Module_Code,
                Assigned_Date = DateTime.UtcNow,
                IsActive = true
            };

            _context.Tutor_Modules.Add(assignment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tutor assigned to module.", assignmentId = assignment.Tutor_Module_ID });
        }

        // DELETE: api/TutorModule/unassign/{tutorId}/{moduleCode}
        [HttpDelete("unassign/{tutorId}/{moduleCode}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UnassignTutorFromModule(int tutorId, string moduleCode)
        {
            var assignment = await _context.Tutor_Modules
                .FirstOrDefaultAsync(tm => tm.Tutor_ID == tutorId
                    && tm.Module_Code == moduleCode
                    && tm.IsActive);

            if (assignment == null)
                return NotFound("Assignment not found.");

            assignment.IsActive = false;
            await _context.SaveChangesAsync();

            return Ok("Tutor unassigned from module.");
        }
    }
}

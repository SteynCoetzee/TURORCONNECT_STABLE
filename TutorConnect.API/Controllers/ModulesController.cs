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
    public class ModulesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ModulesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Modules (Everyone can see available modules)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ModuleReturnDto>>> GetModules([FromQuery] int? studentId = null)
        {
            // If studentId is provided, return only enrolled modules for that student
            if (studentId.HasValue && studentId.Value > 0)
            {
                var enrolledModules = await _context.Student_Modules
                    .Where(sm => sm.Student_ID == studentId.Value && sm.IsActive)
                    .Include(sm => sm.Module)
                    .Select(sm => sm.Module)
                    .Select(m => new ModuleReturnDto
                    {
                        Module_Code = m!.Module_Code,
                        Module_Name = m.Module_Name,
                        Module_Description = m.Module_Description,
                        Module_Price = m.Module_Price
                    })
                    .ToListAsync();

                return Ok(enrolledModules);
            }

            // Return all available modules (for browsing before enrollment)
            var modules = await _context.Modules
                .Select(m => new ModuleReturnDto
                {
                    Module_Code = m.Module_Code,
                    Module_Name = m.Module_Name,
                    Module_Description = m.Module_Description,
                    Module_Price = m.Module_Price
                })
                .ToListAsync();

            return Ok(modules);
        }

        // POST: api/Modules (4.1 Create module - Admin only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Module>> CreateModule(ModuleCreateDto request)
        {
            if (await _context.Modules.AnyAsync(m => m.Module_Code == request.Module_Code))
            {
                return BadRequest("A module with this code already exists.");
            }

            var newModule = new Module
            {
                Module_Code = request.Module_Code,
                Module_Name = request.Module_Name,
                Module_Description = request.Module_Description,
                Module_Price = request.Module_Price
            };

            _context.Modules.Add(newModule);
            await _context.SaveChangesAsync();

            return Ok("Module created successfully.");
        }

        // PUT: api/Modules/{code} (4.3 Update module - Admin only)
        [HttpPut("{code}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateModule(string code, ModuleCreateDto request)
        {
            var module = await _context.Modules.FindAsync(code);
            if (module == null) return NotFound("Module not found.");

            module.Module_Name = request.Module_Name;
            module.Module_Description = request.Module_Description;
            module.Module_Price = request.Module_Price;

            await _context.SaveChangesAsync();
            return Ok("Module updated successfully.");
        }

        // DELETE: api/Modules/{code} (4.4 Delete module - Admin only)
        [HttpDelete("{code}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteModule(string code)
        {
            var module = await _context.Modules.FindAsync(code);
            if (module == null) return NotFound("Module not found.");

            _context.Modules.Remove(module);
            await _context.SaveChangesAsync();
            return Ok("Module deleted successfully.");
        }
    }
}
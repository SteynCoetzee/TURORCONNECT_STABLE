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
    public class ModuleResourcesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ModuleResourcesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Module_Resource>>> GetResources()
        {
            return await _context.Module_Resources.ToListAsync();
        }

        [HttpGet("module/{moduleCode}")]
        public async Task<ActionResult<IEnumerable<Module_Resource>>> GetResourcesByModule(string moduleCode)
        {
            var resources = await _context.Module_Resources
                .Where(r => r.Module_Code == moduleCode)
                .ToListAsync();
            return Ok(resources);
        }

        [HttpPost]
        [Authorize(Roles = "Tutor,Admin")]
        public async Task<ActionResult<Module_Resource>> CreateResource(ResourceCreateDto request)
        {
            var newResource = new Module_Resource
            {
                Module_Resource_Name = request.Module_Resource_Name,
                Module_Resource_Type_ID = request.Module_Resource_Type_ID,
                Module_Code = request.Module_Code
            };

            _context.Module_Resources.Add(newResource);
            await _context.SaveChangesAsync();

            return Ok("Resource uploaded successfully.");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Tutor,Admin")]
        public async Task<IActionResult> DeleteResource(int id)
        {
            var resource = await _context.Module_Resources.FindAsync(id);
            if (resource == null)
                return NotFound("Resource not found.");

            _context.Module_Resources.Remove(resource);
            await _context.SaveChangesAsync();
            return Ok("Resource deleted.");
        }
    }
}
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
    public class TestimonialsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TestimonialsController(AppDbContext context) { _context = context; }

        // GET: For the public website (Only shows Approved ones)
        [HttpGet("approved")]
        public async Task<ActionResult> GetApprovedTestimonials()
        {
            return Ok(await _context.Testimonials.Where(t => t.IsApproved == true).ToListAsync());
        }

        // GET: For the Admin Dashboard (Shows ones waiting for review)
        [HttpGet("pending")]
        public async Task<ActionResult> GetPendingTestimonials()
        {
            return Ok(await _context.Testimonials.Where(t => t.IsApproved == false).ToListAsync());
        }

        // POST: A student submits a new testimonial
        [HttpPost]
        public async Task<ActionResult> CreateTestimonial(TestimonialCreateDto request)
        {
            var testimonial = new Testimonial
            {
                Testimonial_Description = request.Description,
                Student_ID = request.Student_ID,
                Testimonial_Category_ID = request.Testimonial_Category_ID,
                IsApproved = false // ALWAYS false initially. Admins must review!
            };
            _context.Testimonials.Add(testimonial);
            await _context.SaveChangesAsync();
            return Ok("Testimonial submitted for admin approval.");
        }

        // GET: All testimonials for a student
        [HttpGet("student/{studentId}")]
        public async Task<ActionResult> GetStudentTestimonials(int studentId)
            => Ok(await _context.Testimonials.Where(t => t.Student_ID == studentId).ToListAsync());

        // PUT: An Admin clicks "Approve"
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> ApproveTestimonial(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null) return NotFound("Testimonial not found.");

            testimonial.IsApproved = true;
            await _context.SaveChangesAsync();
            return Ok("Testimonial approved for public display.");
        }

        // PUT: Student updates their testimonial (2.11 Update Testimonial)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTestimonial(int id, TestimonialUpdateDto request)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null) return NotFound("Testimonial not found.");

            testimonial.Testimonial_Description = request.Description;
            testimonial.Testimonial_Category_ID = request.Testimonial_Category_ID;
            testimonial.IsApproved = false; // Reset approval after edit
            await _context.SaveChangesAsync();
            return Ok("Testimonial updated. Awaiting admin approval.");
        }

        // DELETE: Student deletes their testimonial (2.12 Delete Testimonial)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTestimonial(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null) return NotFound("Testimonial not found.");

            _context.Testimonials.Remove(testimonial);
            await _context.SaveChangesAsync();
            return Ok("Testimonial deleted.");
        }
    }
}
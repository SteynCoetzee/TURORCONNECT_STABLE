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
    public class ReviewsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ReviewsController(AppDbContext context) { _context = context; }

        // --- TUTOR REVIEWS ---
        [HttpGet("tutor/{tutorId}")]
        public async Task<ActionResult> GetTutorReviews(int tutorId)
            => Ok(await _context.Tutor_Reviews.Where(r => r.Tutor_ID == tutorId).ToListAsync());

        [HttpPost("tutor")]
        public async Task<ActionResult> CreateTutorReview(TutorReviewCreateDto request)
        {
            var review = new Tutor_Review
            {
                Tutor_Rating = request.Rating,
                Student_ID = request.Student_ID,
                Tutor_ID = request.Tutor_ID
            };
            _context.Tutor_Reviews.Add(review);
            await _context.SaveChangesAsync();
            return Ok("Tutor reviewed successfully.");
        }

        // --- SESSION REVIEWS ---
        [HttpGet("session/{sessionId}")]
        public async Task<ActionResult> GetSessionReviews(int sessionId)
            => Ok(await _context.Session_Reviews.Where(r => r.Session_ID == sessionId).ToListAsync());

        [HttpPost("session")]
        public async Task<ActionResult> CreateSessionReview(SessionReviewCreateDto request)
        {
            var review = new Session_Review
            {
                Session_Rating = request.Rating,
                Session_Description = request.Description,
                Student_ID = request.Student_ID,
                Session_ID = request.Session_ID
            };
            _context.Session_Reviews.Add(review);
            await _context.SaveChangesAsync();
            return Ok("Session reviewed successfully.");
        }
    }
}
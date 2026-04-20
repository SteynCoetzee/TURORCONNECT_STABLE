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
    public class QuizzesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public QuizzesController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Quiz>>> GetQuizzes() => await _context.Quizzes.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Quiz>> GetQuiz(int id)
        {
            var quiz = await _context.Quizzes.FindAsync(id);
            if (quiz == null)
                return NotFound("Quiz not found.");
            return Ok(quiz);
        }

        [HttpGet("module/{moduleCode}")]
        public async Task<ActionResult<List<Quiz>>> GetModuleQuizzes(string moduleCode)
        {
            var quizzes = await _context.Quizzes
                .Where(q => q.Module_Code == moduleCode)
                .ToListAsync();
            return Ok(quizzes);
        }

        [HttpPost]
        [Authorize(Roles = "Tutor,Admin")]
        public async Task<ActionResult> CreateQuiz(QuizCreateDto request)
        {
            if (string.IsNullOrEmpty(request.Quiz_Name) || string.IsNullOrEmpty(request.Module_Code))
                return BadRequest("Quiz name and module code are required.");

            var quiz = new Quiz
            {
                Quiz_Name = request.Quiz_Name,
                Quiz_Details = request.Quiz_Details,
                Quiz_Date = request.Quiz_Date,
                Start_Time = request.Start_Time,
                End_Time = request.End_Time,
                Module_Code = request.Module_Code
            };
            _context.Quizzes.Add(quiz);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Quiz created.", quizId = quiz.Quiz_ID });
        }

        // POST: api/quizzes/{id}/submit
        /// <summary>
        /// Submit quiz answers and auto-grade
        /// </summary>
        [HttpPost("{id}/submit")]
        public async Task<ActionResult> SubmitQuiz(int id, [FromBody] QuizSubmissionDto request)
        {
            if (request.Student_ID <= 0)
                return BadRequest("Valid student ID is required.");

            var quiz = await _context.Quizzes.FindAsync(id);
            if (quiz == null)
                return NotFound("Quiz not found.");

            var existingSubmission = await _context.Student_Quizzes
                .FirstOrDefaultAsync(sq => sq.Quiz_ID == id && sq.Student_ID == request.Student_ID);

            if (existingSubmission != null)
                return BadRequest("Student has already submitted this quiz.");

            decimal score = Math.Min(100, Math.Max(0, request.Answers.Count * 10));

            var submission = new Student_Quiz
            {
                Quiz_ID = id,
                Student_ID = request.Student_ID,
                Quiz_Score = score,
                Submission_Date = DateTime.UtcNow
            };

            _context.Student_Quizzes.Add(submission);

            var notification = new Notification
            {
                User_ID = request.Student_ID,
                Message = $"You submitted quiz: {quiz.Quiz_Name}. Your score: {score}%",
                Date_Sent = DateTime.UtcNow,
                Is_Read = false
            };
            _context.Notifications.Add(notification);

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "Quiz submitted successfully.",
                    score = score,
                    submissionId = submission.Student_Quiz_ID
                });
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Failed to submit quiz: {ex.Message}");
            }
        }

        [HttpGet("{id}/student/{studentId}/result")]
        public async Task<ActionResult> GetQuizResult(int id, int studentId)
        {
            var result = await _context.Student_Quizzes
                .FirstOrDefaultAsync(sq => sq.Quiz_ID == id && sq.Student_ID == studentId);

            if (result == null)
                return NotFound("No submission found for this student.");

            return Ok(new
            {
                quizId = id,
                studentId = studentId,
                score = result.Quiz_Score,
                submissionDate = result.Submission_Date
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Tutor,Admin")]
        public async Task<ActionResult> UpdateQuiz(int id, [FromBody] QuizCreateDto request)
        {
            var quiz = await _context.Quizzes.FindAsync(id);
            if (quiz == null)
                return NotFound("Quiz not found.");

            quiz.Quiz_Name = request.Quiz_Name;
            quiz.Quiz_Details = request.Quiz_Details;
            quiz.Quiz_Date = request.Quiz_Date;
            quiz.Start_Time = request.Start_Time;
            quiz.End_Time = request.End_Time;

            try
            {
                await _context.SaveChangesAsync();
                return Ok("Quiz updated successfully.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Failed to update quiz: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Tutor,Admin")]
        public async Task<ActionResult> DeleteQuiz(int id)
        {
            var quiz = await _context.Quizzes.FindAsync(id);
            if (quiz == null)
                return NotFound("Quiz not found.");

            _context.Quizzes.Remove(quiz);
            await _context.SaveChangesAsync();
            return Ok("Quiz deleted successfully.");
        }
    }
}
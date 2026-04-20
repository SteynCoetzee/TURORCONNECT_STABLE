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
    public class AssignmentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AssignmentsController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Assignment>>> GetAssignments() => await _context.Assignments.ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Assignment>> GetAssignment(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment == null)
                return NotFound("Assignment not found.");
            return Ok(assignment);
        }

        [HttpGet("module/{moduleCode}")]
        public async Task<ActionResult<List<Assignment>>> GetModuleAssignments(string moduleCode)
        {
            var assignments = await _context.Assignments
                .Where(a => a.Module_Code == moduleCode)
                .ToListAsync();
            return Ok(assignments);
        }

        [HttpPost]
        [Authorize(Roles = "Tutor,Admin")]
        public async Task<ActionResult> CreateAssignment(AssignmentCreateDto request)
        {
            if (string.IsNullOrEmpty(request.Assignment_Name) || string.IsNullOrEmpty(request.Module_Code))
                return BadRequest("Assignment name and module code are required.");

            var assignment = new Assignment
            {
                Assignment_Name = request.Assignment_Name,
                Assignment_Date = request.Assignment_Date,
                Module_Code = request.Module_Code
            };
            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Assignment created.", assignmentId = assignment.Assignment_ID });
        }

        // POST: api/assignments/{id}/submit
        /// <summary>
        /// Submit assignment file
        /// </summary>
        [HttpPost("{id}/submit")]
        public async Task<IActionResult> SubmitAssignment(int id, [FromForm] int studentId, [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required.");

            const long maxFileSize = 50 * 1024 * 1024; // 50MB
            if (file.Length > maxFileSize)
                return BadRequest($"File size exceeds maximum of {maxFileSize / (1024 * 1024)}MB.");

            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".txt", ".ppt", ".pptx", ".xls", ".xlsx", ".zip" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
                return BadRequest($"File type not allowed. Allowed types: {string.Join(", ", allowedExtensions)}");

            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment == null)
                return NotFound("Assignment not found.");

            // Create uploads directory if it doesn't exist
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "assignments");
            Directory.CreateDirectory(uploadsDir);

            // Generate unique filename
            var fileName = $"{studentId}_{assignment.Assignment_ID}_{DateTime.UtcNow:yyyyMMddHHmmss}{fileExtension}";
            var filePath = Path.Combine(uploadsDir, fileName);

            // Save file
            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save file: {ex.Message}");
            }

            // Create submission record
            var submission = new Assignment_Submission
            {
                Assignment_ID = id,
                Student_ID = studentId,
                File_Name = file.FileName,
                File_Path = $"/uploads/assignments/{fileName}",
                File_Type = fileExtension.TrimStart('.'),
                File_Size = file.Length,
                Submission_Date = DateTime.UtcNow
            };

            _context.Assignment_Submissions.Add(submission);

            // Send notification
            var notification = new Notification
            {
                User_ID = studentId,
                Message = $"Assignment '{assignment.Assignment_Name}' submitted successfully.",
                Date_Sent = DateTime.UtcNow,
                Is_Read = false
            };
            _context.Notifications.Add(notification);

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "Assignment submitted successfully.",
                    submissionId = submission.Submission_ID,
                    fileName = file.FileName
                });
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Failed to save submission: {ex.Message}");
            }
        }

        // GET: api/assignments/{id}/submissions
        [HttpGet("{id}/submissions")]
        [Authorize(Roles = "Tutor,Admin")]
        public async Task<ActionResult<List<AssignmentSubmissionViewDto>>> GetAssignmentSubmissions(int id)
        {
            var submissions = await _context.Assignment_Submissions
                .Where(s => s.Assignment_ID == id)
                .Select(s => new AssignmentSubmissionViewDto
                {
                    Submission_ID = s.Submission_ID,
                    Assignment_ID = s.Assignment_ID,
                    Student_ID = s.Student_ID,
                    File_Name = s.File_Name,
                    Submission_Date = s.Submission_Date,
                    Grade = s.Grade,
                    Feedback = s.Feedback
                })
                .ToListAsync();

            return Ok(submissions);
        }

        // PUT: api/assignments/{assignmentId}/submissions/{submissionId}/grade
        /// <summary>
        /// Grade a student submission
        /// </summary>
        [HttpPut("{assignmentId}/submissions/{submissionId}/grade")]
        [Authorize(Roles = "Tutor,Admin")]
        public async Task<IActionResult> GradeSubmission(int assignmentId, int submissionId, [FromBody] dynamic gradeRequest)
        {
            var submission = await _context.Assignment_Submissions.FindAsync(submissionId);
            if (submission == null)
                return NotFound("Submission not found.");

            decimal? grade = gradeRequest.grade;
            string? feedback = gradeRequest.feedback;

            if (grade < 0 || grade > 100)
                return BadRequest("Grade must be between 0 and 100.");

            submission.Grade = grade;
            submission.Feedback = feedback;
            submission.Feedback_Date = DateTime.UtcNow;

            // Send notification to student
            var notification = new Notification
            {
                User_ID = submission.Student_ID,
                Message = $"Your assignment has been graded: {grade}%",
                Date_Sent = DateTime.UtcNow,
                Is_Read = false
            };
            _context.Notifications.Add(notification);

            try
            {
                await _context.SaveChangesAsync();
                return Ok("Submission graded successfully.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Failed to grade submission: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Tutor,Admin")]
        public async Task<IActionResult> UpdateAssignment(int id, [FromBody] AssignmentCreateDto request)
        {
            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment == null)
                return NotFound("Assignment not found.");

            assignment.Assignment_Name = request.Assignment_Name;
            assignment.Assignment_Date = request.Assignment_Date;

            try
            {
                await _context.SaveChangesAsync();
                return Ok("Assignment updated successfully.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Failed to update assignment: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Tutor,Admin")]
        public async Task<IActionResult> DeleteAssignment(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment == null)
                return NotFound("Assignment not found.");

            _context.Assignments.Remove(assignment);
            await _context.SaveChangesAsync();
            return Ok("Assignment deleted successfully.");
        }
    }
}
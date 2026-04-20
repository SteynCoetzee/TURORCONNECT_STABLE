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
    public class GradesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public GradesController(AppDbContext context) { _context = context; }

        // GET: api/grades/student/{studentId}
        /// <summary>
        /// Get all grades for a student across all modules
        /// </summary>
        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<List<GradeViewDto>>> GetStudentGrades(int studentId)
        {
            var grades = new List<GradeViewDto>();

            // Get quiz grades
            var quizGrades = await _context.Student_Quizzes
                .Include(sq => sq.Quiz)
                .Where(sq => sq.Student_ID == studentId)
                .Select(sq => new GradeViewDto
                {
                    Grade_ID = sq.Student_Quiz_ID,
                    Assessment_Name = sq.Quiz != null ? sq.Quiz.Quiz_Name : "Unknown Quiz",
                    Assessment_Type = "Quiz",
                    Score = sq.Quiz_Score,
                    Total_Points = 100, // Assuming out of 100
                    Percentage = sq.Quiz_Score,
                    Feedback = null,
                    Grade_Date = sq.Quiz != null ? sq.Quiz.Quiz_Date : DateTime.UtcNow
                })
                .ToListAsync();

            grades.AddRange(quizGrades);

            // Get assignment grades
            var assignmentGrades = await _context.Assignment_Submissions
                .Include(asub => asub.Assignment)
                .Where(asub => asub.Student_ID == studentId && asub.Grade.HasValue)
                .Select(asub => new GradeViewDto
                {
                    Grade_ID = asub.Submission_ID,
                    Assessment_Name = asub.Assignment != null ? asub.Assignment.Assignment_Name : "Unknown Assignment",
                    Assessment_Type = "Assignment",
                    Score = asub.Grade ?? 0,
                    Total_Points = 100, // Assuming out of 100
                    Percentage = (asub.Grade ?? 0),
                    Feedback = asub.Feedback,
                    Grade_Date = asub.Feedback_Date ?? DateTime.UtcNow
                })
                .ToListAsync();

            grades.AddRange(assignmentGrades);

            return Ok(grades.OrderByDescending(g => g.Grade_Date).ToList());
        }

        // GET: api/grades/student/{studentId}/module/{moduleCode}
        /// <summary>
        /// Get grades for a student in a specific module
        /// </summary>
        [HttpGet("student/{studentId}/module/{moduleCode}")]
        public async Task<ActionResult<List<GradeViewDto>>> GetStudentModuleGrades(int studentId, string moduleCode)
        {
            var grades = new List<GradeViewDto>();

            // Get quiz grades for module
            var quizGrades = await _context.Student_Quizzes
                .Include(sq => sq.Quiz)
                .Where(sq => sq.Student_ID == studentId && sq.Quiz != null && sq.Quiz.Module_Code == moduleCode)
                .Select(sq => new GradeViewDto
                {
                    Grade_ID = sq.Student_Quiz_ID,
                    Assessment_Name = sq.Quiz != null ? sq.Quiz.Quiz_Name : "Unknown Quiz",
                    Assessment_Type = "Quiz",
                    Score = sq.Quiz_Score,
                    Total_Points = 100,
                    Percentage = sq.Quiz_Score,
                    Feedback = null,
                    Grade_Date = sq.Quiz != null ? sq.Quiz.Quiz_Date : DateTime.UtcNow
                })
                .ToListAsync();

            grades.AddRange(quizGrades);

            // Get assignment grades for module
            var assignmentGrades = await _context.Assignment_Submissions
                .Include(asub => asub.Assignment)
                .Where(asub => asub.Student_ID == studentId 
                    && asub.Grade.HasValue 
                    && asub.Assignment != null 
                    && asub.Assignment.Module_Code == moduleCode)
                .Select(asub => new GradeViewDto
                {
                    Grade_ID = asub.Submission_ID,
                    Assessment_Name = asub.Assignment != null ? asub.Assignment.Assignment_Name : "Unknown Assignment",
                    Assessment_Type = "Assignment",
                    Score = asub.Grade ?? 0,
                    Total_Points = 100,
                    Percentage = (asub.Grade ?? 0),
                    Feedback = asub.Feedback,
                    Grade_Date = asub.Feedback_Date ?? DateTime.UtcNow
                })
                .ToListAsync();

            grades.AddRange(assignmentGrades);

            if (grades.Count == 0)
                return Ok(new List<GradeViewDto>());

            return Ok(grades.OrderByDescending(g => g.Grade_Date).ToList());
        }

        // GET: api/grades/quiz/{quizId}/student/{studentId}
        /// <summary>
        /// Get specific quiz grade for a student
        /// </summary>
        [HttpGet("quiz/{quizId}/student/{studentId}")]
        public async Task<ActionResult<GradeViewDto>> GetQuizGrade(int quizId, int studentId)
        {
            var quizGrade = await _context.Student_Quizzes
                .Include(sq => sq.Quiz)
                .FirstOrDefaultAsync(sq => sq.Quiz_ID == quizId && sq.Student_ID == studentId);

            if (quizGrade == null)
                return NotFound("Grade not found.");

            var gradeDto = new GradeViewDto
            {
                Grade_ID = quizGrade.Student_Quiz_ID,
                Assessment_Name = quizGrade.Quiz != null ? quizGrade.Quiz.Quiz_Name : "Unknown Quiz",
                Assessment_Type = "Quiz",
                Score = quizGrade.Quiz_Score,
                Total_Points = 100,
                Percentage = quizGrade.Quiz_Score,
                Feedback = null,
                Grade_Date = quizGrade.Quiz != null ? quizGrade.Quiz.Quiz_Date : DateTime.UtcNow
            };

            return Ok(gradeDto);
        }

        // GET: api/grades/average/student/{studentId}
        /// <summary>
        /// Get average grade for a student across all assessments
        /// </summary>
        [HttpGet("average/student/{studentId}")]
        public async Task<ActionResult<object>> GetStudentAverageGrade(int studentId)
        {
            var quizScores = await _context.Student_Quizzes
                .Where(sq => sq.Student_ID == studentId)
                .Select(sq => sq.Quiz_Score)
                .ToListAsync();

            var assignmentScores = await _context.Assignment_Submissions
                .Where(asub => asub.Student_ID == studentId && asub.Grade.HasValue)
                .Select(asub => asub.Grade ?? 0)
                .ToListAsync();

            var allScores = new List<decimal>();
            allScores.AddRange(quizScores);
            allScores.AddRange(assignmentScores);

            var averageGrade = allScores.Count > 0 ? allScores.Average() : 0;

            return Ok(new
            {
                studentId = studentId,
                averageGrade = Math.Round(averageGrade, 2),
                totalAssessments = allScores.Count,
                quizCount = quizScores.Count,
                assignmentCount = assignmentScores.Count
            });
        }
    }
}

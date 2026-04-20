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
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AttendanceController(AppDbContext context) { _context = context; }

        [HttpGet("session/{sessionId}")]
        public async Task<ActionResult> GetAttendance(int sessionId)
        {
            return Ok(await _context.Session_Attendances.Where(a => a.Session_ID == sessionId).ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult> MarkAttendance(AttendanceCreateDto request)
        {
            var attendance = new Session_Attendance
            {
                Session_ID = request.Session_ID,
                Student_ID = request.Student_ID,
                Attendance_Status_ID = request.Attendance_Status_ID,
                Session_Attendance_Name = $"Session {request.Session_ID} - Student {request.Student_ID}" // Auto-generates the name!
            };
            _context.Session_Attendances.Add(attendance);
            await _context.SaveChangesAsync();
            return Ok("Attendance recorded successfully.");
        }
    }
}
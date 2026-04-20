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
    public class LogHoursController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LogHoursController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/LogHours — all records (admin view)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Log_Hours>>> GetLoggedHours()
        {
            return await _context.Log_Hours.ToListAsync();
        }

        // GET: api/LogHours/tutor/{tutorId} — specific tutor's hours (3.2 View tutor hours)
        [HttpGet("tutor/{tutorId}")]
        public async Task<ActionResult<IEnumerable<Log_Hours>>> GetTutorHours(int tutorId)
        {
            var hours = await _context.Log_Hours
                .Where(l => l.Tutor_ID == tutorId)
                .OrderByDescending(l => l.Log_Hours_Date)
                .ToListAsync();
            return Ok(hours);
        }

        // POST: api/LogHours — create new log entry (3.1 Add tutor hours)
        [HttpPost]
        public async Task<ActionResult<Log_Hours>> LogTime(LogHoursCreateDto request)
        {
            var newLog = new Log_Hours
            {
                Log_Hours_Date = request.Log_Hours_Date,
                Log_Hours_Time = request.Log_Hours_Time,
                Log_Hours_Amount = request.Log_Hours_Amount,
                Tutor_ID = request.Tutor_ID
            };

            _context.Log_Hours.Add(newLog);
            await _context.SaveChangesAsync();

            return Ok("Tutor hours logged successfully.");
        }

        // PUT: api/LogHours/{id} — update log entry (3.3 Update tutor hours)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLogHours(int id, LogHoursCreateDto request)
        {
            var log = await _context.Log_Hours.FindAsync(id);
            if (log == null) return NotFound("Log entry not found.");

            log.Log_Hours_Date = request.Log_Hours_Date;
            log.Log_Hours_Time = request.Log_Hours_Time;
            log.Log_Hours_Amount = request.Log_Hours_Amount;

            await _context.SaveChangesAsync();
            return Ok("Log entry updated successfully.");
        }

        // DELETE: api/LogHours/{id} — delete log entry (3.4 Delete tutor hours)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLogHours(int id)
        {
            var log = await _context.Log_Hours.FindAsync(id);
            if (log == null) return NotFound("Log entry not found.");

            _context.Log_Hours.Remove(log);
            await _context.SaveChangesAsync();
            return Ok("Log entry deleted successfully.");
        }
    }
}
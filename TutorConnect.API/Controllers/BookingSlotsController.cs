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
    public class BookingSlotsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public BookingSlotsController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking_Slot>>> GetSlots() => await _context.Booking_Slots.ToListAsync();

        // GET: api/BookingSlots/tutor/{tutorId}
        [HttpGet("tutor/{tutorId}")]
        public async Task<ActionResult<IEnumerable<Booking_Slot>>> GetSlotsByTutor(int tutorId)
        {
            var slots = await _context.Booking_Slots
                .Where(s => s.Tutor_ID == tutorId)
                .OrderBy(s => s.Slot_Date)
                .ThenBy(s => s.Slot_Time)
                .ToListAsync();
            return Ok(slots);
        }

        // GET: api/BookingSlots/available
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<Booking_Slot>>> GetAvailableSlots()
        {
            var slots = await _context.Booking_Slots
                .Where(s => !s.Is_Booked)
                .OrderBy(s => s.Slot_Date)
                .ThenBy(s => s.Slot_Time)
                .ToListAsync();
            return Ok(slots);
        }

        [HttpPost]
        public async Task<ActionResult> CreateSlot(BookingSlotCreateDto request)
        {
            var slot = new Booking_Slot
            {
                Slot_Date = request.Slot_Date,
                Slot_Time = request.Slot_Time,
                Session_Type = request.Session_Type,
                Tutor_ID = request.Tutor_ID,
                Is_Booked = false
            };
            _context.Booking_Slots.Add(slot);
            await _context.SaveChangesAsync();
            return Ok("Booking slot created.");
        }

        // DELETE: api/BookingSlots/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSlot(int id)
        {
            var slot = await _context.Booking_Slots.FindAsync(id);
            if (slot == null) return NotFound("Slot not found.");
            if (slot.Is_Booked) return BadRequest("Cannot delete a slot that is already booked.");
            _context.Booking_Slots.Remove(slot);
            await _context.SaveChangesAsync();
            return Ok("Booking slot deleted.");
        }
    }
}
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
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public BookingsController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking>>> GetBookings() => await _context.Bookings.Include(b => b.Booking_Slot).ToListAsync();

        [HttpPost]
        public async Task<ActionResult> BookSession(BookingCreateDto request)
        {
            var slot = await _context.Booking_Slots.FindAsync(request.Booking_Slot_ID);
            if (slot == null || slot.Is_Booked) return BadRequest("Slot is unavailable.");

            var booking = new Booking
            {
                Student_ID = request.Student_ID,
                Booking_Slot_ID = request.Booking_Slot_ID
            };

            // Lock the slot so no one else can take it!
            slot.Is_Booked = true;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return Ok("Session successfully booked.");
        }
    }
}
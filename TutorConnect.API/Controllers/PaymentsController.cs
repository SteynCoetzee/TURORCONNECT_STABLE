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
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PaymentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Payments/student/5 (Use Case 5.10 View Payment)
        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<IEnumerable<PaymentReturnDto>>> GetStudentPayments(int studentId)
        {
            var payments = await _context.Payments
                .Where(p => p.Student_ID == studentId)
                .Select(p => new PaymentReturnDto
                {
                    Payment_ID = p.Payment_ID,
                    Amount = p.Amount,
                    Payment_Date = p.Payment_Date,
                    Payment_Status = p.Payment_Status,
                    Bank = p.Bank,
                    Payment_Reference = p.Payment_Reference,
                    Module_Code = p.Module_Code
                })
                .ToListAsync();

            return Ok(payments);
        }

        // POST: api/Payments (Use Case 5.9 Make Payment via EFT/Ozow)
        [HttpPost]
        public async Task<ActionResult<Payment>> MakePayment(PaymentCreateDto request)
        {
            var newPayment = new Payment
            {
                Amount = request.Amount,
                Payment_Date = DateTime.UtcNow,
                Payment_Status = "Pending", // Admin must verify the EFT clears!
                Account_Name = request.Account_Name,
                Account_Number = request.Account_Number,
                Branch_Code = request.Branch_Code,
                Bank = request.Bank,
                Payment_Reference = request.Payment_Reference,
                Student_ID = request.Student_ID,
                Module_Code = request.Module_Code
            };

            _context.Payments.Add(newPayment);

            // BONUS: Generate an automatic notification for the student!
            var notification = new Notification
            {
                Message = $"Your payment of R{request.Amount} for {request.Module_Code} has been logged and is Pending Verification.",
                Date_Sent = DateTime.UtcNow,
                User_ID = request.Student_ID
            };
            _context.Notifications.Add(notification);

            await _context.SaveChangesAsync();

            return Ok("Payment details submitted successfully. Status is Pending.");
        }
    }
}
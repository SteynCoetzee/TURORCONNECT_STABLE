using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TutorConnect.API.Data;
using TutorConnect.API.DTOs;
using TutorConnect.API.Models;

namespace TutorConnect.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [ApiController]
    public class AdminContentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AdminContentController(AppDbContext context) { _context = context; }

        // ─── FAQ CATEGORIES ────────────────────────────────────────────────────

        [HttpGet("faq-categories")]
        [AllowAnonymous]
        public async Task<ActionResult> GetFAQCategories()
            => Ok(await _context.FAQ_Categories.ToListAsync());

        [HttpPost("faq-categories")]
        public async Task<ActionResult> CreateFAQCategory(FAQCategoryCreateDto request)
        {
            var cat = new FAQ_Category { Category_Name = request.Category_Name };
            _context.FAQ_Categories.Add(cat);
            await _context.SaveChangesAsync();
            return Ok("FAQ category created.");
        }

        [HttpPut("faq-categories/{id}")]
        public async Task<IActionResult> UpdateFAQCategory(int id, FAQCategoryCreateDto request)
        {
            var cat = await _context.FAQ_Categories.FindAsync(id);
            if (cat == null) return NotFound();
            cat.Category_Name = request.Category_Name;
            await _context.SaveChangesAsync();
            return Ok("FAQ category updated.");
        }

        [HttpDelete("faq-categories/{id}")]
        public async Task<IActionResult> DeleteFAQCategory(int id)
        {
            var cat = await _context.FAQ_Categories.FindAsync(id);
            if (cat == null) return NotFound();
            _context.FAQ_Categories.Remove(cat);
            await _context.SaveChangesAsync();
            return Ok("FAQ category deleted.");
        }

        // ─── FAQs ──────────────────────────────────────────────────────────────

        [HttpGet("faqs")]
        [AllowAnonymous]
        public async Task<ActionResult> GetFAQs()
            => Ok(await _context.FAQs.ToListAsync());

        [HttpPost("faqs")]
        public async Task<ActionResult> CreateFAQ(FAQCreateDto request)
        {
            var faq = new FAQ
            {
                Question = request.Question,
                Answer = request.Answer,
                FAQ_Category_ID = request.FAQ_Category_ID
            };
            _context.FAQs.Add(faq);
            await _context.SaveChangesAsync();
            return Ok("FAQ added successfully.");
        }

        [HttpPut("faqs/{id}")]
        public async Task<IActionResult> UpdateFAQ(int id, FAQUpdateDto request)
        {
            var faq = await _context.FAQs.FindAsync(id);
            if (faq == null) return NotFound();
            faq.Question = request.Question;
            faq.Answer = request.Answer;
            faq.FAQ_Category_ID = request.FAQ_Category_ID;
            await _context.SaveChangesAsync();
            return Ok("FAQ updated.");
        }

        [HttpDelete("faqs/{id}")]
        public async Task<IActionResult> DeleteFAQ(int id)
        {
            var faq = await _context.FAQs.FindAsync(id);
            if (faq == null) return NotFound();
            _context.FAQs.Remove(faq);
            await _context.SaveChangesAsync();
            return Ok("FAQ deleted.");
        }

        // ─── MEDIA CONTENT ─────────────────────────────────────────────────────

        [HttpGet("media")]
        public async Task<ActionResult> GetMedia()
            => Ok(await _context.Media_Contents.ToListAsync());

        [HttpPost("media")]
        public async Task<ActionResult> CreateMedia(MediaCreateDto request)
        {
            var media = new Media_Content
            {
                Media_Name = request.Media_Name,
                Media_Address = request.Media_Address
            };
            _context.Media_Contents.Add(media);
            await _context.SaveChangesAsync();
            return Ok("Media content added.");
        }

        [HttpPut("media/{id}")]
        public async Task<IActionResult> UpdateMedia(int id, MediaCreateDto request)
        {
            var media = await _context.Media_Contents.FindAsync(id);
            if (media == null) return NotFound();
            media.Media_Name = request.Media_Name;
            media.Media_Address = request.Media_Address;
            await _context.SaveChangesAsync();
            return Ok("Media content updated.");
        }

        [HttpDelete("media/{id}")]
        public async Task<IActionResult> DeleteMedia(int id)
        {
            var media = await _context.Media_Contents.FindAsync(id);
            if (media == null) return NotFound();
            _context.Media_Contents.Remove(media);
            await _context.SaveChangesAsync();
            return Ok("Media content deleted.");
        }

        // ─── HELP PAGES ────────────────────────────────────────────────────────

        [HttpGet("help-pages")]
        [AllowAnonymous]
        public async Task<ActionResult> GetHelpPages()
            => Ok(await _context.Help_Pages.ToListAsync());

        [HttpPost("help-pages")]
        public async Task<ActionResult> CreateHelpPage(HelpPageCreateDto request)
        {
            var page = new Help_Page
            {
                Help_Page_Title = request.Help_Page_Title,
                Help_Page_Description = request.Help_Page_Description
            };
            _context.Help_Pages.Add(page);
            await _context.SaveChangesAsync();
            return Ok("Help page created.");
        }

        [HttpPut("help-pages/{id}")]
        public async Task<IActionResult> UpdateHelpPage(int id, HelpPageCreateDto request)
        {
            var page = await _context.Help_Pages.FindAsync(id);
            if (page == null) return NotFound();
            page.Help_Page_Title = request.Help_Page_Title;
            page.Help_Page_Description = request.Help_Page_Description;
            await _context.SaveChangesAsync();
            return Ok("Help page updated.");
        }

        [HttpDelete("help-pages/{id}")]
        public async Task<IActionResult> DeleteHelpPage(int id)
        {
            var page = await _context.Help_Pages.FindAsync(id);
            if (page == null) return NotFound();
            _context.Help_Pages.Remove(page);
            await _context.SaveChangesAsync();
            return Ok("Help page deleted.");
        }

        // ─── HELP RESOURCES ────────────────────────────────────────────────────

        [HttpGet("help-resources")]
        [AllowAnonymous]
        public async Task<ActionResult> GetHelpResources()
            => Ok(await _context.Help_Resources.ToListAsync());

        [HttpPost("help-resources")]
        public async Task<ActionResult> CreateHelpResource(HelpResourceCreateDto request)
        {
            var resource = new Help_Resource { Video_URL = request.Video_URL };
            _context.Help_Resources.Add(resource);
            await _context.SaveChangesAsync();
            return Ok("Help resource added.");
        }

        [HttpPut("help-resources/{id}")]
        public async Task<IActionResult> UpdateHelpResource(int id, HelpResourceCreateDto request)
        {
            var resource = await _context.Help_Resources.FindAsync(id);
            if (resource == null) return NotFound();
            resource.Video_URL = request.Video_URL;
            await _context.SaveChangesAsync();
            return Ok("Help resource updated.");
        }

        [HttpDelete("help-resources/{id}")]
        public async Task<IActionResult> DeleteHelpResource(int id)
        {
            var resource = await _context.Help_Resources.FindAsync(id);
            if (resource == null) return NotFound();
            _context.Help_Resources.Remove(resource);
            await _context.SaveChangesAsync();
            return Ok("Help resource deleted.");
        }

        // ─── TESTIMONIAL CATEGORIES ────────────────────────────────────────────

        [HttpGet("testimonial-categories")]
        public async Task<ActionResult> GetTestimonialCategories()
            => Ok(await _context.Testimonial_Categories.ToListAsync());

        [HttpPost("testimonial-categories")]
        public async Task<ActionResult> CreateTestimonialCategory(TestimonialCategoryCreateDto request)
        {
            var cat = new Testimonial_Category { Test_Category_Name = request.Test_Category_Name };
            _context.Testimonial_Categories.Add(cat);
            await _context.SaveChangesAsync();
            return Ok("Testimonial category created.");
        }

        [HttpPut("testimonial-categories/{id}")]
        public async Task<IActionResult> UpdateTestimonialCategory(int id, TestimonialCategoryCreateDto request)
        {
            var cat = await _context.Testimonial_Categories.FindAsync(id);
            if (cat == null) return NotFound();
            cat.Test_Category_Name = request.Test_Category_Name;
            await _context.SaveChangesAsync();
            return Ok("Testimonial category updated.");
        }

        [HttpDelete("testimonial-categories/{id}")]
        public async Task<IActionResult> DeleteTestimonialCategory(int id)
        {
            var cat = await _context.Testimonial_Categories.FindAsync(id);
            if (cat == null) return NotFound();
            _context.Testimonial_Categories.Remove(cat);
            await _context.SaveChangesAsync();
            return Ok("Testimonial category deleted.");
        }
    }
}

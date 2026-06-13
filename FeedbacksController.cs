using Microsoft.AspNetCore.Mvc;
using StudentEventManagement.DTOs;
using StudentEventManagement.Services;

namespace StudentEventManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeedbacksController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;

        public FeedbacksController(IFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }

        // POST api/feedback
        [HttpPost]
        [Route("/api/feedback")]
        public async Task<IActionResult> SubmitFeedback([FromBody] FeedbackCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, message) = await _feedbackService.SubmitFeedbackAsync(dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }
    }
}

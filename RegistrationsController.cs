using Microsoft.AspNetCore.Mvc;
using StudentEventManagement.DTOs;
using StudentEventManagement.Services;

namespace StudentEventManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationsController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        // POST api/registrations
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterStudentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, message) = await _registrationService.RegisterStudentAsync(dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }
    }
}

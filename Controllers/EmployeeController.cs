using AIPractise_exercise.Models;
using AIPractise_exercise.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Text;

namespace AIPractise_exercise.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeAIService aIService;
        private readonly EmployeeService services;
        public EmployeeController(EmployeeAIService service, EmployeeService _services)
        {
            aIService = service;
            services = _services;
        }
        [HttpGet]
        public async Task<List<Employee>> Get()
        {
            return await services.GetAllEmployees();
        }
        [HttpGet("ask")]
        public async Task<IActionResult> AskEmployee([FromQuery] string question)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return BadRequest("Question is required.");
            }
            var response = await aIService.AskEmployeeQuestion(question);
            return Ok(new
            {
                Question = question,
                Answer = response
            });

        }
    }
}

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
        //private readonly string _apiKey;
        public EmployeeController(EmployeeAIService service)//, IConfiguration config
        {
            aIService = service;
            //_apiKey = config["Gemini:ApiKey"];
        }
        [HttpGet("ask")]
        public async Task<IActionResult> AskEmployee([FromQuery]string question)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return BadRequest("Question is required.");
            }
            var response = aIService.AskEmployeeQuestion(question);
            return Ok(new
            {
                Question = question,
                Answer = response
            });

        }
    }
}

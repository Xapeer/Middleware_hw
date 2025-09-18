using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class Controller1 : Controller
{
    [HttpGet("test-get")]
    public IActionResult TestGet()
    {
        return View();
    }
    
    [HttpPost("test-post")]
    public IActionResult TestPost()
    {
        return Ok();
    }
}
using Microsoft.AspNetCore.Mvc;

namespace SayHelloProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SayHello : ControllerBase
{
    [HttpGet]
    public string Greet(string name)
    {
        return $"Hello, {name} it's a great day to be alive!";
    }
}

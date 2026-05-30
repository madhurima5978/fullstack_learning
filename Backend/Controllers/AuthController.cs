using Microsoft.AspNetCore.Mvc;
using Backend.Models;
using Backend.Data;
namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("register")]
    public IActionResult Register(LoginRequest request)
    {
        User user = new User
        {
            Email = request.Email,
            Password = request.Password,
            Role = "User"
        };

        _context.Users.Add(user);

        _context.SaveChanges();

        return Ok("User saved successfully to DB");
    }

[HttpGet("test")]
public string Test()
{
    return "Hey love!! how's your dayy";
}

[HttpGet("hello/{name}")]
public IActionResult Hello(string name){
    return BadRequest($"Hello {name}");
}

[HttpPost("login")]
public IActionResult Login(LoginRequest req){
    return Ok($"Welcome {req.Email}");
}



}
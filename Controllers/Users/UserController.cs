using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.DTOs.Registration_Login;
using NotesApi.Models;
using NotesApi.Services;
using System.Security.Claims;

namespace NotesApi.Controllers.Users
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _appcontext;
        private readonly IPasswordHasher _passwordservice;
        private readonly ITokenService _tokenService;
        public UserController(AppDbContext appcontext, IPasswordHasher passwordservice, ITokenService tokenService)
        {
            _appcontext = appcontext;
            _passwordservice = passwordservice;
            _tokenService = tokenService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> UserRegistration(RegistrationDto userdetails)
        {
            try
            {
                var email = userdetails.Email.Trim().ToLowerInvariant();
                if (await _appcontext.Users.AnyAsync(u =>u.Email == email && !u.IsDeleted))
                    return BadRequest("Email already exists");
                string hashedpassword = _passwordservice.HashPassword(userdetails.Password);
                var user = new User
                {

                    Email = userdetails.Email.Trim().ToLowerInvariant(),
                    PasswordHash = hashedpassword,
                    FirstName = userdetails.FirstName,
                    LastName = userdetails.LastName
                };
                _appcontext.Add(user);
                await _appcontext.SaveChangesAsync();
                return Ok(new { user.Id, user.Email, message = "Registered successfully" });

            }
            catch (Exception)
            {
                return StatusCode(500, "Registration failed, Internal server Error");
            }
        }


        [HttpPost("Login")]
        public async Task<IActionResult> UserLogin(LoginDto logindetails)
        {
            try
            {
                var email = logindetails.Email.Trim().ToLowerInvariant();
                var user = await _appcontext.Users.FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted);
                if(user == null)
                    return Unauthorized("Invalid Email or credentials.");

                 if(!_passwordservice.VerifyPassword(logindetails.Password,user.PasswordHash))
                    return Unauthorized("Invalid Email or credentials.");
                string token = _tokenService.GenerateToken(user);
                return Ok(new
                {
                    token,
                    user = new { user.Id, user.FirstName, user.LastName, user.Email }
                   
                });
            }
            catch(Exception)
            {
                return StatusCode(500, "login failed,Internal server Error");
            }
        }
        [Authorize]
        [HttpPut("UpdateUser")]
        public async Task<IActionResult> UpdateUser(UpdateUserDto userdetails)
        {

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized(); 

            var user = await _appcontext.Users.FirstOrDefaultAsync(u => u.Id == userdetails.Id && !u.IsDeleted );

            if (user == null)
                return NotFound("User Id does not exists");

            user.FirstName = userdetails.FirstName.Trim();
            user.LastName = userdetails.LastName.Trim();
            user.UpdatedAt = DateTime.UtcNow;

            await _appcontext.SaveChangesAsync();
            return Ok(  new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.UpdatedAt
            });
        }
    }
}

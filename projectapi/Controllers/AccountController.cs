
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using projectapi.Dtos;
using projectapi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static System.Net.WebRequestMethods;

namespace projectapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration configuration;
        public AccountController(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            this.configuration = configuration;
        }
        [HttpPost("register")]
        public async Task<IActionResult>Register(RegisterDto registerDto)
        {
            if(ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser
                {
                    UserName = registerDto.UserName,
                    Email = registerDto.Email
                };
                var result =  await _userManager.CreateAsync(user, registerDto.Password);

                if(result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "User");
                    return Ok("User registered successfully");
                }
                else
                {
                    foreach(var error in result.Errors)
                    {
                        ModelState.AddModelError(error.Code, error.Description);
                    }
                }


            }
            return BadRequest(ModelState);
        }
        [HttpPost("login")]
        public async Task<IActionResult> login(LoginDto loginDto)
        {
            if(ModelState.IsValid)
            {
                var user=await _userManager.FindByEmailAsync(loginDto.Email);
                if (user == null)
                    return BadRequest("the email or password isn't vaild");
                if( await _userManager.CheckPasswordAsync(user, loginDto.Password))
                {

                    var Claims = new List<Claim>();
                    Claims.Add(new Claim(ClaimTypes.Name, user.UserName))   ;
                    Claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id))   ;
                    Claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                    var roles= await _userManager.GetRolesAsync(user);
                    foreach(var role in roles)
                    {
                        Claims.Add(new Claim(ClaimTypes.Role, role));    
                    }
                    SecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["jwt:Key"]));
                    SigningCredentials signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                    JwtSecurityToken token = new JwtSecurityToken(
                        issuer: configuration["jwt:Issuer"],
                        audience:configuration["jwt:Audience"],
                        claims: Claims,
                        expires: DateTime.Now.AddHours(2),
                        signingCredentials: signingCredentials
                    );

                 return Ok(new
                    {
                        token= new JwtSecurityTokenHandler().WriteToken(token),
                        expiration = token.ValidTo
                    });

                }
                else
                {
                    return Unauthorized();

                }
               
            }
            return BadRequest(ModelState);
        }
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new { message = "User logged out successfully" });
        }

    }
}

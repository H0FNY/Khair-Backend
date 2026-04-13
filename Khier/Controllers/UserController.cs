using AutoMapper;
using Khier.DTO;
using Khier.DTO.User;
using Khier.Models;
using Khier.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace Khier.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly UserManager<User> _userManager;

        public UserController(UnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration, UserManager<User> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _configuration = configuration;
            _userManager = userManager;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDTO dto)
        {
            if (_unitOfWork.UserRepo.Get(u => u.UserName == dto.Username).Any())
                return BadRequest("Username already exists");
            if (_unitOfWork.UserRepo.Get(u => u.PhoneNumber == dto.Phone).Any())
                return BadRequest("Phone already exists");

            var user = new User
            {
                UserName = dto.Username,
                Name = dto.Name,
                PhoneNumber = dto.Phone,
                Address = dto.Address,
                Email = dto.Email,
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors.Select(e => e.Description));
            }
            return Ok("تم حفظ المستخدم");
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromForm] string Username, [FromForm] string Password)
        {
            var user = _userManager.Users.FirstOrDefault(u => u.UserName == Username);
            if (user == null) return NotFound("اسم المستخدم او كلمة المرور غير صحيحة");

            var check = await _userManager.CheckPasswordAsync(user, Password);
            if (!check) return NotFound("اسم المستخدم او كلمة المرور غير صحيحة");


            if (!user.IsAuth) return BadRequest("لم يتم تأكيد المستخدم من قبل الادارة");

            var jwtSection = _configuration.GetSection("Jwt");
            var secret = jwtSection.GetValue<string>("Secret");
            var issuer = jwtSection.GetValue<string>("Issuer");
            var audience = jwtSection.GetValue<string>("Audience");
            var minutes = jwtSection.GetValue<int>("TokenExpirationMinutes");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(minutes),
                signingCredentials: creds);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new { Token = tokenString, Expires = token.ValidTo, UserId = user.Id });
        }

        [HttpGet("profile/{id}")]
        public IActionResult GetProfile(string id)
        {
            var user = _unitOfWork.UserRepo.Get(u => u.Id == id).FirstOrDefault();
            if (user == null) return NotFound();
            var dto = _mapper.Map<UserProfileDTO>(user);
            return Ok(dto);
        }

        [HttpPut("update")]
        public IActionResult Update([FromBody] UserUpdateDTO dto)
        {
            var user = _unitOfWork.UserRepo.Get(u => u.Id == dto.Id).FirstOrDefault();
            if (user == null) return NotFound();

            if ((user.PhoneNumber != dto.Phone && _unitOfWork.UserRepo.Get(u=>u.PhoneNumber==dto.Phone).Any()) || _unitOfWork.PhoneRepo.Get(u => u.PhoneNumber == dto.Phone).Any())
                return BadRequest("رقم الهاتف مسجل من قبل");

            user.Name = dto.Name;
            user.PhoneNumber = dto.Phone;
            user.Address = dto.Address;

            _unitOfWork.UserRepo.Update(user);
            _unitOfWork.Save();
            return NoContent();
        }

        [HttpPost("UploadPhoto/{id}")]
        public async Task<IActionResult> UploadPhoto(string id, IFormFile photo)
        {
            var user = _unitOfWork.UserRepo.Get(u => u.Id == id).FirstOrDefault();
            if (user == null) return NotFound();
            if (photo == null) return BadRequest("لم تقم بتحدد صورة ");

            var result = await FileUpload.UploadAsync(photo, _unitOfWork.Cloudinary);
            user.ProfileImageUrl = result.Url.ToString();
            _unitOfWork.UserRepo.Update(user);
            _unitOfWork.Save();
            return CreatedAtAction(nameof(GetProfile), new { id = user.Id }, new { user.ProfileImageUrl });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var user = _unitOfWork.UserRepo.Get(u => u.Id == id).FirstOrDefault();
            if (user == null) return NotFound();
            _unitOfWork.UserRepo.Delete(user);
            _unitOfWork.Save();
            return NoContent();
        }
    }
}

using InterviewAnalyzer.Application.DTO;
using InterviewAnalyzer.Application.Interfaces.Services;
using InterviewAnalyzer.Application.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InterviewAnalyzer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(
            IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
       RegisterUserRequest request)
        {
            var response = await _userService.RegisterUser(request);

            return Ok(new ApiResponse<UserResponse>
            {
                Success = true,
                Message = "User registered successfully",
                Data = response
            });
        }
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsers();

            return Ok(new ApiResponse<List<UserResponse>>
            {
                Success = true,
                Message = "Users fetched successfully.",
                Data = users
            });
        }
    }
}

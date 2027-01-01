using AutoMapper;
using EstatePlanningVillage.Data;
using EstatePlanningVillage.DTOs;
using EstatePlanningVillage.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstatePlanningVillage.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(ApplicationDbContext context, IMapper mapper, IAuthService authService) : ControllerBase
    {

        private readonly ApplicationDbContext _context = context;

        private readonly IMapper _mapper = mapper;

        private readonly IAuthService _authService = authService;

        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<UserDTO>>> Register([FromBody] RegistrationRequestDTO registrationRequestDTO)
        {
            try
            {
                if (registrationRequestDTO == null)
                {
                    return BadRequest(ApiResponse<UserDTO>.BadRequest("Registration data is required."));
                }

                if (await _authService.IsEmailExistsAsync(registrationRequestDTO.Email))
                {
                    return Conflict(ApiResponse<UserDTO>.Conflict($"User with email {registrationRequestDTO.Email} already exists."));
                }

                var user = await _authService.RegisterAsync(registrationRequestDTO);

                if (user == null)
                {
                    return BadRequest(ApiResponse<UserDTO>.BadRequest("Failed registration."));
                }

                var response = ApiResponse<UserDTO>.CreatedAt(user, "User registered successfully.");

                return CreatedAtAction(nameof(Register), response);
            }
            catch(Exception ex)
            {
                var errorResponse = ApiResponse<UserDTO>.Error(StatusCodes.Status500InternalServerError, "An error occurred while processing the request.", new { ExceptionMessage = ex.Message });

                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }
    }
}

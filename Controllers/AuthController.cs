using AutoMapper;
using EstatePlanningVillage.Data;
using EstatePlanningVillage.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstatePlanningVillage.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly ApplicationDbContext _context;

        private readonly IMapper _mapper;

        public AuthController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<UserDTO>>> Register(RegistrationRequestDTO registrationRequestDTO)
        {
            var villas = await _context.Villas.ToListAsync();

            var villaDTOs = _mapper.Map<IList<VillaDTO>>(villas);

            var response = ApiResponse<IEnumerable<VillaDTO>>.Ok(villaDTOs, "Villas retrieved successfully");

            return Ok(response);
        }
    }
}

using AutoMapper;
using EstatePlanningVillage.Data;
using EstatePlanningVillage.DTOs;
using EstatePlanningVillage.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EstatePlanningVillage.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VillasController : ControllerBase
    {

        private readonly ApplicationDbContext _context;

        private readonly IMapper _mapper;

        public VillasController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/<VillasController>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VillaDTO>>>> GetAll()
        {
            var villas = await _context.Villas.ToListAsync();

            var villaDTOs = _mapper.Map<IList<VillaDTO>>(villas);

            var response = ApiResponse<IEnumerable<VillaDTO>>.Ok(villaDTOs, "Villas retrieved successfully");

            return Ok(response);
        }

        // GET api/<VillasController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> GetVillaById(int id)
        {
            try
            {
                if(id <= 0)
                {
                    return NotFound(ApiResponse<object>.NotFound("Villa ID must be greater tban 0."));
                }

                var villa = await _context.Villas.FindAsync(id);

                if(villa == null)
                {
                    return NotFound(ApiResponse<object>.NotFound("Villa not found."));
                }

                return Ok(ApiResponse<VillaDTO>.Ok(_mapper.Map<VillaDTO>(villa), "Villa retrieved successfully"));
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error(500, "An error occurred while processing your request.", new { Message = $"{ex.Message}" });

                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        // POST api/<VillasController>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> CreateVilla([FromBody] VillaCreateDTO villaDTO)
        {
            try
            {
                if (villaDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villas data is required", new { Message = "Villa data is invalid." }));
                }

                var duplicateVilla = await _context.Villas.FirstOrDefaultAsync(v => v.Name.ToLower() == villaDTO.Name.ToLower());

                if (duplicateVilla != null)
                {
                    return Conflict(ApiResponse<object>.Conflict($"A villa with the same name '{villaDTO.Name}' already exists."));
                }

                Villa villa = _mapper.Map<Villa>(villaDTO);

                _context.Villas.Add(villa);

                await _context.SaveChangesAsync();

                //return CreatedAtAction(nameof(GetVillaById), new { id = villa.Id }, _mapper.Map<VillaDTO>(villa));

                var response = ApiResponse<VillaDTO>.CreatedAt(_mapper.Map<VillaDTO>(villa), "Villa created successfully");

                return CreatedAtAction(nameof(GetVillaById), new { id = villa.Id }, response);
            }
            catch (Exception ex)
            {
                //return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");

                var errorResponse = ApiResponse<object>.Error(500, "An error occurred while processing your request.", new { Message = $"{ex.Message}" });

                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        // PUT api/<VillasController>/5
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> UpdateVilla(int id, [FromBody] UpdateVillaDTO updateVilla)
        {
            try
            {
                if(updateVilla == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Invalid villa data.", new { Message = "Villa data is invalid." }));
                }

                if(id != updateVilla.Id)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa ID mismatch.", new { Message = "Villa ID mismatch." }));
                }

                var existingVilla = await _context.Villas.FirstOrDefaultAsync(v => v.Id == id);

                if(existingVilla == null)
                {
                    return NotFound(ApiResponse<object>.NotFound("Villa not found."));
                }

                var duplicateVilla = await _context.Villas.FirstOrDefaultAsync(v => v.Name.ToLower() == updateVilla.Name.ToLower() && v.Id != id);

                if (duplicateVilla != null)
                {
                    return Conflict(ApiResponse<object>.Conflict($"A villa with the same name '{updateVilla.Name}' already exists."));
                }

                _mapper.Map(updateVilla, existingVilla);

                existingVilla.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                //return Ok(existingVilla);

                return Ok(ApiResponse<VillaDTO>.Ok(_mapper.Map<VillaDTO>(existingVilla), "Villa updated successfully"));
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error(500, "An error occurred while processing your request.", new { Message = $"{ex.Message}" });

                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }

        // DELETE api/<VillasController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<VillaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<object>>> DeleteVilla(int id)
        {
            try
            {
                var existingVilla = await _context.Villas.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);

                if (existingVilla == null)
                {
                    return NotFound(ApiResponse<object>.NotFound("Villa not found."));
                }

                _context.Villas.Remove(existingVilla);

                await _context.SaveChangesAsync();

                return Ok(ApiResponse<object>.NoContent("Villa deleted successfully"));
            }
            catch(Exception ex)
            {
                var errorResponse = ApiResponse<object>.Error(500, "An error occurred while processing your request.", new { Message = $"{ex.Message}" });

                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
        }
    }
}

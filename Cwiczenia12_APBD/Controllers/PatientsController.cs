using System.Threading.Tasks;
using Cwiczenia12_APBD.DTOs;
using Cwiczenia12_APBD.Exceptions;
using Cwiczenia12_APBD.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cwiczenia12_APBD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly IDbService _dbService;

        public PatientsController(IDbService dbService)
        {
            _dbService = dbService;
        }
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery]string? search)
        {
            var result = await _dbService.GetPatients(search);
            return Ok(result);
        }

        [HttpPost("{pesel}/bedassignments")]
        public async Task<IActionResult> Post([FromRoute] string pesel, [FromBody] AssignBedDTO assignBedDto)
        {
            try
            {
                await _dbService.AssignBeds(pesel, assignBedDto);
                return Created();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);   
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}

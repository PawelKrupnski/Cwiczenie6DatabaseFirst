using Apbd6.DTOs;
using Apbd6.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Apbd6.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPatient(string? search)
        {

            try
            {
                var patients = await _patientService.GetPatients(search);
                return Ok(patients);
            }
            catch (Exceptions.NotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost("{pesel}/bedassignments")]
        public async Task<IActionResult> AssignBed(string pesel, [FromBody] CreateBedAssingmentDto dto)
        {
            try
            {
                await _patientService.AssignBed(pesel, dto);
                return Ok();
            }
            catch (Exceptions.NotFoundException e)
            {
                {
                    return NotFound(e.Message);
                }
            }
        }
    }
}

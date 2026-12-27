using CareSync.Application.DTOs.Patient;
using CareSync.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareSync.API.Controllers
{
    public class PatientsController : BaseController
    {
        private readonly IPatientService patientService;

        public PatientsController(IPatientService patientService)
        {
            this.patientService = patientService;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var patients = await patientService.GetAllAsync();
            return Ok(patients);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await patientService.GetByIdAsync(id);
            return HandleResult(result);
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var result = await patientService.GetMyProfileAsync(User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Patient")]
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyProfile(UpdatePatientDto dto)
        {
            var result = await patientService.UpdateMyProfileAsync(dto, User);
            return HandleResult(result);
        }
    }
}

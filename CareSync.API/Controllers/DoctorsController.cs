using CareSync.Application.DTOs.Doctor;
using CareSync.API.DTOs;
using CareSync.Application.IServices;
using CareSync.Application.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareSync.API.Controllers
{
    public class DoctorsController : BaseController
    {
        private readonly IDoctorService doctorService;
        private readonly IImageService imageService;

        public DoctorsController(IDoctorService doctorService, IImageService imageService)
        {
            this.doctorService = doctorService;
            this.imageService = imageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] DoctorParams doctorParams)
        {
            var doctors = await doctorService.GetAllAsync(doctorParams);

            return Ok(doctors);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await doctorService.GetByIdAsync(id);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}/edit")]
        public async Task<IActionResult> GetForEdit(int id)
        {
            var result = await doctorService.GetForEditAsync(id);
            return HandleResult(result);
        }

        [Authorize(Roles = "Doctor")]
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var result = await doctorService.GetMyProfileAsync(User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Doctor")]
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyProfile(UpdateDoctorProfileDto dto)
        {
            var result = await doctorService.UpdateMyProfileAsync(dto, User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Doctor")]
        [HttpPost("me/image")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> UploadMyImage([FromForm] UploadImageDto dto)
        {
            using var stream = dto.Image.OpenReadStream();
            var result = await imageService.UploadDoctorImageAsync(null, User, stream, dto.Image.FileName, dto.Image.Length);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/image")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> UploadImage(int id, [FromForm] UploadImageDto dto)
        {
            using var stream = dto.Image.OpenReadStream();
            var result = await imageService.UploadDoctorImageAsync(id, User, stream, dto.Image.FileName, dto.Image.Length);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateDoctorDto dto)
        {
            var result = await doctorService.CreateAsync(dto);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto)
        {
            var result = await doctorService.UpdateAsync(id, dto);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await doctorService.DeleteAsync(id);
            return HandleResult(result);
        }
    }
}

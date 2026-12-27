using CareSync.Application.Common;
using CareSync.Application.DTOs;
using System.Security.Claims;

namespace CareSync.Application.IServices
{
    public interface IImageService
    {
        Task<Result<ImageDto>> UploadDoctorImageAsync(int? doctorId, ClaimsPrincipal user, Stream image, string fileName, long length);

        Task<Result<ImageDto>> UploadDepartmentImageAsync(int departmentId, Stream image, string fileName, long length);
    }
}

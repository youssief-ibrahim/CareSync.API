using CareSync.Application.Common;
using CareSync.Application.DTOs;
using CareSync.Application.IServices;
using CareSync.Application.Specifications;
using CareSync.Domain.Contracts;
using CareSync.Domain.Entities.Departments;
using CareSync.Domain.Entities.Doctors;
using CareSync.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Buffers.Binary;
using System.Security.Claims;

namespace CareSync.Application.Services
{
    public class ImageService : IImageService
    {
        private const int MaxFileSize = 5 * 1024 * 1024;
        private readonly IUnitOfWork unitOfWork;
        private readonly string webRootPath;
        private readonly ILogger<ImageService> logger;

        public ImageService(IUnitOfWork unitOfWork, string webRootPath, ILogger<ImageService> logger)
        {
            this.unitOfWork = unitOfWork;
            this.webRootPath = webRootPath;
            this.logger = logger;
        }

        public async Task<Result<ImageDto>> UploadDoctorImageAsync(int? doctorId, ClaimsPrincipal user, Stream image, string fileName, long length)
        {
            Doctor? doctor;

            if (doctorId.HasValue)
            {
                if (!user.IsInRole(nameof(UserRole.Admin)))
                    return Result<ImageDto>.Failure("Only admins can upload images by doctor ID.", ErrorType.Forbidden);

                doctor = await unitOfWork.GetRepository<Doctor, int>().GetByIdAsync(doctorId.Value);
            }
            else
            {
                var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrWhiteSpace(userId) || !user.IsInRole(nameof(UserRole.Doctor)))
                    return Result<ImageDto>.Failure("Invalid doctor identity.", ErrorType.Unauthorized);

                var spec = new DoctorSpecifications(userId);
                doctor = await unitOfWork.GetRepository<Doctor, int>().GetWithSpecificationAsync(spec);
            }

            if (doctor == null)
                return Result<ImageDto>.Failure("Doctor not found.", ErrorType.NotFound);

            return await ReplaceImageAsync(image, fileName, length, "doctors", doctor.Id, doctor.PictureUrl,
                url => doctor.PictureUrl = url);
        }

        public async Task<Result<ImageDto>> UploadDepartmentImageAsync(int departmentId, Stream image, string fileName, long length)
        {
            var department = await unitOfWork.GetRepository<Department, int>().GetByIdAsync(departmentId);

            if (department == null)
                return Result<ImageDto>.Failure("Department not found.", ErrorType.NotFound);

            return await ReplaceImageAsync(image, fileName, length, "departments", department.Id, department.PictureUrl,
                url => department.PictureUrl = url);
        }

        private async Task<Result<ImageDto>> ReplaceImageAsync(Stream image, string fileName, long length,
            string folder, int id, string? previousUrl, Action<string?> setPictureUrl)
        {
            if (length <= 0 || length > MaxFileSize)
                return Result<ImageDto>.Failure("Image must be non-empty and at most 5 MB.", ErrorType.Validation);

            if (string.IsNullOrWhiteSpace(fileName) || fileName.Contains('/') || fileName.Contains('\\') || fileName.Contains(':'))
                return Result<ImageDto>.Failure("Invalid image file name.", ErrorType.Validation);

            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            if (!IsSupported(extension))
                return Result<ImageDto>.Failure("Only JPG, JPEG, PNG and WEBP images are allowed.", ErrorType.Validation);

            var bytes = new byte[(int)length + 1];
            var count = await image.ReadAtLeastAsync(bytes, bytes.Length, throwOnEndOfStream: false);

            if (count != length || !HasValidSignature(bytes.AsSpan(0, count), extension))
                return Result<ImageDto>.Failure("Invalid image content or file size.", ErrorType.Validation);

            var directory = GetImageDirectory(folder);
            var name = $"{id}-{Guid.NewGuid():N}{extension}";
            var path = Path.Combine(directory, name);
            var pictureUrl = $"/images/{folder}/{name}";
            var created = false;
            var saved = false;

            try
            {
                await using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true))
                {
                    created = true;
                    await file.WriteAsync(bytes.AsMemory(0, count));
                }

                setPictureUrl(pictureUrl);

                saved = await unitOfWork.SaveChangesAsync() > 0;

                if (!saved)
                    return Result<ImageDto>.Failure("Image could not be saved.", ErrorType.Conflict);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Result<ImageDto>.Failure("The record changed during upload.", ErrorType.Conflict);
            }
            finally
            {
                if (created && !saved)
                {
                    setPictureUrl(previousUrl);
                    DeleteFile(path);
                }
            }

            DeletePreviousImage(previousUrl, folder, directory, id);

            return Result<ImageDto>.Success(new ImageDto { PictureUrl = pictureUrl });
        }

        private static bool IsSupported(string extension)
        {
            return extension is ".jpg" or ".jpeg" or ".png" or ".webp";
        }

        private static bool HasValidSignature(ReadOnlySpan<byte> bytes, string extension)
        {
            return extension switch
            {
                ".jpg" or ".jpeg" => bytes.Length > 4 && bytes.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }),
                ".png" => bytes.Length >= 33 && bytes.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })
                    && bytes.Slice(12, 4).SequenceEqual("IHDR"u8),
                ".webp" => bytes.Length >= 20 && bytes.StartsWith("RIFF"u8) && bytes.Slice(8, 4).SequenceEqual("WEBP"u8)
                    && BinaryPrimitives.ReadUInt32LittleEndian(bytes.Slice(4, 4)) == bytes.Length - 8
                    && (bytes.Slice(12, 4).SequenceEqual("VP8 "u8) || bytes.Slice(12, 4).SequenceEqual("VP8L"u8)
                        || bytes.Slice(12, 4).SequenceEqual("VP8X"u8)),
                _ => false
            };
        }

        private string GetImageDirectory(string folder)
        {
            var images = Path.Combine(webRootPath, "images");
            var directory = Path.Combine(images, folder);

            foreach (var path in new[] { webRootPath, images, directory })
            {
                if (Directory.CreateDirectory(path).Attributes.HasFlag(FileAttributes.ReparsePoint))
                    throw new IOException("Image directories cannot be symbolic links.");
            }

            return directory;
        }

        private void DeletePreviousImage(string? url, string folder, string directory, int id)
        {
            var prefix = $"/images/{folder}/{id}-";

            if (url == null || !url.StartsWith(prefix, StringComparison.Ordinal))
                return;

            var extension = Path.GetExtension(url);

            if (!IsSupported(extension) || url.Length != prefix.Length + 32 + extension.Length)
                return;

            if (!Guid.TryParseExact(url.AsSpan(prefix.Length, 32), "N", out var guid))
                return;

            var name = $"{id}-{guid:N}{extension}";

            if (url == $"/images/{folder}/{name}")
                DeleteFile(Path.Combine(directory, name));
        }

        private void DeleteFile(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                logger.LogWarning(ex, "Could not remove image {ImagePath}.", path);
            }
        }
    }
}

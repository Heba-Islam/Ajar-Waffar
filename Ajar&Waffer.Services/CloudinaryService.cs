using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.IdentityDTOs;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class CloudinaryService : IFileStorageService
    {
        private readonly Cloudinary _cloudinary;
        public CloudinaryService(IConfiguration configuration)
        {
            var config = configuration.GetSection("Cloudinary");

            var account = new Account(
                config["CloudName"],
                config["ApiKey"],
                config["ApiSecret"]
            );

            _cloudinary = new Cloudinary(account);
            _cloudinary.Api.Secure = true; 
        }

        public async Task<Result<bool>> DeleteImageAsync(string publicId)
        {
            var deleteParams = new DeletionParams(publicId);
            var result = await _cloudinary.DestroyAsync(deleteParams);

            if (result.Error is not null)
                return Result<bool>.Failure(
                    null,
                    "حدث خطأ أثناء حذف الصورة",
                    result.Error.Message
                );

            return Result<bool>.Success(true,"تم حذف الصورة بنجاح", "Image deleted successfully");

        }

        public async Task<Result<FileUploadResultDTO>> UploadImageAsync(IFormFile file, string folder)
        {
            if (file is null || file.Length == 0)
                return Result<FileUploadResultDTO>.Failure(
                    null,
                    "يرجى اختيار صورة",
                    "Please select an image"
                );

            var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp" };

            if (!allowedTypes.Contains(file.ContentType.ToLower()))
                return Result<FileUploadResultDTO>.Failure(
                    null,
                    "نوع الملف غير مدعوم",
                    "File type not supported",
                    400
                );

            if (file.Length > 5 * 1024 * 1024)
                return Result<FileUploadResultDTO>.Failure(
                    null,
                    "حجم الصورة كبير جداً",
                    "Image size too large",
                    400
                );

            await using var stream = file.OpenReadStream();

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folder,
                Transformation = new Transformation()
                    
                    .Crop("fill")
                    .Quality("auto")
                    .FetchFormat("auto")
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            if (uploadResult.Error != null)
            {
                throw new Exception(uploadResult.Error.Message);
            }

            if (uploadResult.Error is not null)
                return Result<FileUploadResultDTO>.Failure(
                    null,
                    "حدث خطأ أثناء رفع الصورة",
                    uploadResult.Error.Message,
                    500
                );

            var dto = new FileUploadResultDTO
            {
                Url = uploadResult.SecureUrl.ToString(),
                PublicId = uploadResult.PublicId
            };

            return Result<FileUploadResultDTO>.Success(
                dto,
                "تم رفع الصورة بنجاح",
                "Image uploaded successfully",
                200
            );
        }
    }
}

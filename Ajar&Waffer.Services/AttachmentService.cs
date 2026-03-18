//using Ajar_Waffer.ServicesAbstraction;
//using Ajar_Waffer.Shared.CommonResult;
//using Microsoft.Extensions.Hosting;
//using Microsoft.AspNetCore.Http;

//namespace Ajar_Waffer.Services
//{
//    public class AttachmentService : IAttachmentService
//    {
//        private readonly IHostEnvironment _env;

//        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png" };
//        private const long _maxAllowedSize = 5 * 1024 * 1024; // 5 MB

//        public AttachmentService(IHostEnvironment env)
//        {
//            _env = env;
//        }

//        public Task<Result<bool>> DeleteAsync(string folderName, string fileName)
//        {
//            if (string.IsNullOrEmpty(fileName))
//                return Task.FromResult(Result<bool>.Failure(
//                    "اسم الملف غير صالح",
//                    "Invalid file name"));

//            var filePath = Path.Combine(_env.ContentRootPath, "images", folderName, fileName);

//            if (!File.Exists(filePath))
//                return Task.FromResult(Result<bool>.Failure(
//                    "الملف غير موجود",
//                    "File not found",
//                    404));

//            File.Delete(filePath);

//            return Task.FromResult(Result<bool>.Success(
//                true,
//                "تم حذف الملف بنجاح",
//                "File deleted successfully"));
//        }

//        public async Task<Result<string?>> UploadAsync(string folderName, IFormFile file)
//        {
//            if (file == null || file.Length == 0)
//                return Result<string?>.Failure(
//                    "لا يوجد ملف",
//                    "No file provided");

//            if (file.Length > _maxAllowedSize)
//                return Result<string?>.Failure(
//                    "حجم الملف أكبر من المسموح",
//                    "File size exceeds the maximum allowed size");

//            var extension = Path.GetExtension(file.FileName).ToLower();

//            if (!_allowedExtensions.Contains(extension))
//                return Result<string?>.Failure(
//                    "نوع الملف غير مدعوم",
//                    "Unsupported file type");

//            var uploadsPath = Path.Combine(_env.ContentRootPath, "images", folderName);

//            if (!Directory.Exists(uploadsPath))
//                Directory.CreateDirectory(uploadsPath);

//            var fileName = $"{Guid.NewGuid()}{extension}";
//            var filePath = Path.Combine(uploadsPath, fileName);

//            using var stream = new FileStream(filePath, FileMode.Create);
//            await file.CopyToAsync(stream);

//            return Result<string?>.Success(
//                fileName,
//                "تم رفع الملف بنجاح",
//                "File uploaded successfully");
//        }
//    }
//}

using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IFileStorageService
    {
        Task<Result<FileUploadResultDTO>> UploadImageAsync(IFormFile file, string folder);

        Task<Result<bool>> DeleteImageAsync(string publicId);
    }
}

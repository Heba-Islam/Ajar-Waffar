using Ajar_Waffer.Shared.CommonResult;
using Microsoft.AspNetCore.Mvc;

namespace Ajar_Waffer.API.Factories
{
    public class ApiResponseFactory
    {
        public static IActionResult GenerateApiValidationResponse(ActionContext context)
        {
            var Errors = context.ModelState
                .Where(x => x.Value!.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(e =>
                    Error.Validation(
                        x.Key,
                        e.ErrorMessage,
                        e.ErrorMessage
                       )))
                .ToList();

            var result = Result<object>.Failure(
                errors: Errors,
                messageAr: "خطأ في البيانات المدخلة",
                messageEn:"Validation error",
                statusCode:StatusCodes.Status400BadRequest
                );

            return new BadRequestObjectResult(result);
        }
    }
}

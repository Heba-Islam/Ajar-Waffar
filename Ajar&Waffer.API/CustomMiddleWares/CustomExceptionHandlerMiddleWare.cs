using Ajar_Waffer.Shared.CommonResult;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Ajar_Waffer.API.CustomMiddleWares
{
    public class CustomExceptionHandlerMiddleWare 
    {
        private readonly RequestDelegate next;
        private readonly ILogger<CustomExceptionHandlerMiddleWare> logger;

        public CustomExceptionHandlerMiddleWare(RequestDelegate Next, ILogger<CustomExceptionHandlerMiddleWare> logger)
        {
            next = Next;
            this.logger = logger;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next.Invoke(httpContext);
                await HandleNotFoundEndPointAsync(httpContext);
            }
            catch (Exception ex)
            {
                // Logging
                //Return Custom Error Response
                logger.LogError(ex, "Something Went Wrong");

                var result = Result<string>.Failure(
                new List<Error>
                {
                    Error.Failure(
                        "SERVER_ERROR",
                        "حدث خطأ في السيرفر",
                        "Internal server error")
                },
                "حدث خطأ غير متوقع",
                "Unexpected server error",
                500
                );

                httpContext.Response.StatusCode = 500;
                httpContext.Response.ContentType = "application/json";

                await httpContext.Response.WriteAsync(
                    JsonSerializer.Serialize(result));
            }
        }

        private static async Task HandleNotFoundEndPointAsync(HttpContext httpContext)
        {
            if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound &&
                 !httpContext.Response.HasStarted)
            {
                var result = Result<string>.Failure(
                new List<Error>
                {
                    Error.Failure(
                        "SERVER_ERROR",
                        "",
                        "EndPoint Not Found")
                },
                    statusCode: 404,
                    messageAr: "المسار المطلوب غير موجود",
                    messageEn: "Endpoint not found"
                );

                httpContext.Response.StatusCode = 404;
                httpContext.Response.ContentType = "application/json";

                await httpContext.Response.WriteAsync(
                    JsonSerializer.Serialize(result));
            }
        }

    }

}

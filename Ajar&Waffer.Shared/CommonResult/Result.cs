using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.CommonResult
{
    public class Result<T>
    {
        public bool IsSuccess { get; private set; }

        public T? Data { get; private set; }

        public string MessageAr { get; private set; } = string.Empty;
        public string MessageEn { get; private set; } = string.Empty;

        public int StatusCode { get; private set; }

        public IReadOnlyList<Error>? Errors { get; private set; }

        private Result() { }

        public static Result<T> Success(
            T data,
            string messageAr,
            string messageEn,
            int statusCode = 200)
        {
            return new Result<T>
            {
                IsSuccess = true,
                Data = data,
                MessageAr = messageAr,
                MessageEn = messageEn,
                StatusCode = statusCode
            };
        }

        public static Result<T> Failure(
            List<Error>? errors,
            string messageAr,
            string messageEn,
            int statusCode = 400)
        {
            return new Result<T>
            {
                IsSuccess = false,
                Errors = errors,
                MessageAr = messageAr,
                MessageEn = messageEn,
                StatusCode = statusCode
            };
        }
    }
}

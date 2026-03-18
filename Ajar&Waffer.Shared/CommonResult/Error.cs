using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.CommonResult
{
    public class Error
    {
        private Error(string code, string messageAr, string messageEn, ErrorType type)
        {
            Code = code;
            MessageAr = messageAr;
            MessageEn = messageEn;
            Type = type;
        }

        public string Code { get; }
        public string MessageAr { get; }
        public string MessageEn { get; }
        public ErrorType Type { get; }

        public static Error Validation(string code, string ar, string en)
            => new(code, ar, en, ErrorType.Validation);

        public static Error NotFound(string code, string ar, string en)
            => new(code, ar, en, ErrorType.NotFound);

        public static Error Unauthorized(string code, string ar, string en)
            => new(code, ar, en, ErrorType.Unauthorized);

        public static Error Forbidden(string code, string ar, string en)
            => new(code, ar, en, ErrorType.Forbidden);

        public static Error Failure(string ar, string en, string code= "Faliure")
            => new(code, ar, en, ErrorType.Failure);
    }
}

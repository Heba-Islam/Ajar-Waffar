using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.CommonResult
{
    public static class ErrorCodes
    {
        public const string ProductNotFound = "PRODUCT_NOT_FOUND";
        public const string UserNotFound = "USER_NOT_FOUND";
        public const string InvalidCredentials = "INVALID_CREDENTIALS";
        public const string ValidationError = "VALIDATION_ERROR";
        public const string ItemNotFound = "ITEM_NOT_FOUND";
        public const string ItemUnauthorized = "ITEM_UNAUTHORIZED";
        public const string InvalidCondition = "INVALID_CONDITION";
        public const string InvalidRentUnit = "INVALID_RENT_UNIT";
        public const string CategoryNotFound = "CATEGORY_NOT_FOUND";
        public const string CityNotFound = "CITY_NOT_FOUND";
    }
}

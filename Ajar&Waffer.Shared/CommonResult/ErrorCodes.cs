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


        public const string MessageNotFound = "MESSAGE_NOT_FOUND";
        public const string DeviceNotFound = "DEVICE_NOT_FOUND";
        public const string InvalidFcmToken = "INVALID_FCM_TOKEN";
        public const string MessageSendFailed = "MESSAGE_SEND_FAILED";
        public const string LocationSendFailed = "LOCATION_SEND_FAILED";
        public const string DeviceRegFailed = "DEVICE_REGISTRATION_FAILED";


        public const string ReviewNotFound = "REVIEW_NOT_FOUND";
        public const string ReviewUnauthorized = "REVIEW_UNAUTHORIZED";
        public const string ReviewAlreadyExists = "REVIEW_ALREADY_EXISTS";
        public const string OrderNotCompleted = "ORDER_NOT_COMPLETED";
        public const string InvalidReviewType = "INVALID_REVIEW_TYPE";

        public const string RentalRequestNotFound = "RENTAL_REQUEST_NOT_FOUND";
        public const string RentalRequestUnauthorized = "RENTAL_REQUEST_UNAUTHORIZED";
        public const string DidNotAgreeToRentalTerms = "DID_NOT_AGREE_TO_RENTAL_TERMS";
        public const string IncompleteAddress = "ADDRESS_INCOMPLETE";
        public const string IncompleteUserDetails = "USER_DETAILS_INCOMPLETE";

        public const string ReportNotFound = "REPORT_NOT_FOUND";
        public const string ReportUnauthorized = "REPORT_UNAUTHORIZED";

    }
}

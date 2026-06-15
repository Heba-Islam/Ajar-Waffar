using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.Helpers
{
    // Add this helper class
    public static class ArabicMapper
    {
        public static string MapCondition(string input) => input.Trim() switch
        {
            "أول استخدام" => "BrandNew",
            "جديد" => "New",
            "مستخدم" => "Used",
            "مستخدم بشدة" => "HeavilyUsed",
            _ => input   // if already English, pass through unchanged           
        };

        public static string MapRentUnit(string input) => input.Trim() switch
        {
            "يومي" => "Daily",
            "أسبوعي" => "Weekly",
            "شهري" => "Monthly",
            _ => input
        };

        public static string MapCategory(string input) => input.Trim() switch
        {
            "إلكترونيات" => "Electronics",
            "أجهزة منزلية" => "Home Appliances",
            "مستلزمات أطفال" => "Baby Gear",
            "كتب" => "Books",
            "معدات سفر" => "Travel Gear",
            _ => input
        };

        public static string MapRentalRequestStatus(string input) => input.Trim() switch
        {
            "قيد الموافقة" => "Pending",
            "الجارية" => "Approved",
            "السابقة" => "Completed",
            "المرفوضة" => "Rejected",
            "الملغاة" => "Cancelled",
            _ => input
        };

        public static string MapEgyptianGovernorate(string input) => input.Trim() switch
        {
            "القاهرة" => "Cairo",
            "الإسكندرية" => "Alexandria",
            "الجيزة" => "Giza",
            "الأقصر" => "Luxor",
            "أسوان" => "Aswan",
            "بورسعيد" => "PortSaid",
            "السويس" => "Suez",
            "الإسماعيلية" => "Ismailia",
            "دمياط" => "Damietta",
            "الدقهلية" => "Dakahlia",
            "الشرقية" => "Sharqia",
            "القليوبية" => "Qalyubia",
            "كفر الشيخ" => "Kafr_ElSheikh",
            "الغربية" => "Gharbia",
            "المنوفية" => "Monufia",
            "البحيرة" => "Beheira",
            "الفيوم" => "Faiyum",
            "بني سويف" => "Beni_Suef",
            "المنيا" => "Minya",
            "أسيوط" => "Asyut",
            "سوهاج" => "Sohag",
            "قنا" => "Qena",
            "البحر الأحمر" => "RedSea",
            "الوادي الجديد" => "NewValley",
            "مطروح" => "Matruh",
            "شمال سيناء" => "North_Sinai",
            "جنوب سيناء" => "South_Sinai",
            _ => input
        }; 
        public static string MapReportType(string input) => input.Trim() switch
        {
            "تحرش" => "Harassment",
            "محتوى غير لائق" => "InappropriateContent",
            "سبام" => "Spam",
            "حساب مزيف" => "FakeAccount",
            "احتيال" => "Scam",
            "أخرى" => "Other",
            _ => input
        };
    }
}

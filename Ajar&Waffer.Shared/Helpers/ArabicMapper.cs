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
            "أول استخدام" => "Brand New",
            "جديد" => "New",
            "مستخدم" => "Used",
            "مستخدم بشدة" => "Heavily Used",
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
    }
}

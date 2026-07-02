namespace Ajar_Waffer.Shared.DTOs.ItemDTOs
{
    public class SuggestPriceRequestDTO
    {
        public string CategoryName { get; set; } = default!; 
        public string Condition { get; set; } = default!;
        public string RentUnit { get; set; } = default!;
    }

    public class PriceSuggestionResponseDTO
    {
        public decimal? SuggestedPrice { get; set; }   
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public decimal? AveragePrice { get; set; }
        public bool IsAiEnhanced { get; set; }
        public bool ConditionMatched { get; set; }
        public int SampleSize { get; set; }
        public string MessageAr { get; set; } = default!;
        public string MessageEn { get; set; } = default!;
    }
}
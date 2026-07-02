using Ajar_Waffer.Domain.Entities.ItemModule.Enums;

namespace Ajar_Waffer.Shared.Helpers
{
    public static class PriceNormalizationHelper
    {
        public static decimal ToDailyPrice(decimal price, RentUnit unit) => unit switch
        {
            RentUnit.Daily => price,
            RentUnit.Weekly => price / 7m,
            RentUnit.Monthly => price / 30m,
            _ => price
        };

        public static decimal FromDailyPrice(decimal dailyPrice, RentUnit unit) => unit switch
        {
            RentUnit.Daily => dailyPrice,
            RentUnit.Weekly => dailyPrice * 7m,
            RentUnit.Monthly => dailyPrice * 30m,
            _ => dailyPrice
        };
    }
}
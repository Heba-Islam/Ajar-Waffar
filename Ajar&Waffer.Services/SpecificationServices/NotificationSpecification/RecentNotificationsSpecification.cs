using Ajar_Waffer.Domain.Entities.NotificationModule;

namespace Ajar_Waffer.Services.SpecificationServices.NotificationSpecification
{
    // ── جلب آخر N إشعارات ─────────────────────────────────────────
    public class RecentNotificationsSpecification : BaseSpecification<UserNotification,int>
    {
        public RecentNotificationsSpecification(int take)
        {
            // ترتيب تنازلي + حد أقصى
            AddOrderByDescending(n => n.CreatedAt);
            ApplyPaging(1, take);
        }
    }
}

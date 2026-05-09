using Ajar_Waffer.Domain.Entities.NotificationModule;

namespace Ajar_Waffer.Services.SpecificationServices.NotificationSpecification
{
    // ── جلب كل الأجهزة النشطة (لإرسال لكل المستخدمين) ────────────
    public class AllActiveDevicesSpecification : BaseSpecification<UserDevice,int>
    {
        public AllActiveDevicesSpecification()
            : base(d => d.IsActive)
        {
        }
    }
}

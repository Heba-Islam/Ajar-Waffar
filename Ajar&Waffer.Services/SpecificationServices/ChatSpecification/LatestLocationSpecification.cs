//using Ajar_Waffer.Domain.Entities.ChatModule;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Ajar_Waffer.Services.SpecificationServices.ChatSpecification
//{
//    public class LatestLocationSpecification : BaseSpecification<UserLocation, int>
//    {
//        public LatestLocationSpecification(string userId)
//            : base(l => l.UserId == userId)
//        {
//            AddInclude(l => l.User);
//            AddOrderByDescending(l => l.SharedAt);
//            ApplyPaging(1, 1);
//        }
//    }
//}

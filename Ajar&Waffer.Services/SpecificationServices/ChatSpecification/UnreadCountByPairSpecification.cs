using Ajar_Waffer.Domain.Entities.ChatModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ChatSpecification
{
    public class UnreadCountByPairSpecification: BaseSpecification<Message, int>
    {
        public UnreadCountByPairSpecification(string currentUserId, string otherUserId)
            : base(m =>
                m.SenderId == otherUserId &&
                m.ReceiverId == currentUserId &&
                !m.IsRead)
        {
        }
    }
}

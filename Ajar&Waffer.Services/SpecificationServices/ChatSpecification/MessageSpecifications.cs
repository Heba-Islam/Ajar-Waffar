using Ajar_Waffer.Domain.Entities.ChatModule;
using Ajar_Waffer.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ChatSpecification
{
    public class MessageSpecifications : BaseSpecification<Message, int>
    {
        public MessageSpecifications(string currentUserId, ChatParams p)
            : base(m =>
                (m.SenderId == currentUserId && m.ReceiverId == p.OtherUserId) ||
                (m.SenderId == p.OtherUserId && m.ReceiverId == currentUserId))
        {
            AddInclude(m => m.Sender);
            AddInclude(m => m.Receiver);
            AddOrderByDescending(m => m.SentAt);
            ApplyPaging(p.PageIndex, p.PageSize);
        }
    }
}

using Ajar_Waffer.Domain.Entities.ChatModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ChatSpecification
{
    public class UnreadMessagesSpecification : BaseSpecification<Message, int>
    {
        public UnreadMessagesSpecification(string receiverId)
            : base(m => m.ReceiverId == receiverId && !m.IsRead)
        {
            AddOrderByDescending(m => m.SentAt);
        }
    }
}

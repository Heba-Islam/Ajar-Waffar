using Ajar_Waffer.Domain.Entities.ChatModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ChatSpecification
{
    public class UserConversationsSpecification :BaseSpecification<Message, int>
    {
        public UserConversationsSpecification(string userId)
            : base(m => m.SenderId == userId || m.ReceiverId == userId)
        {
            AddInclude(m => m.Sender);
            AddInclude(m => m.Receiver);
            AddOrderByDescending(m => m.SentAt);
        }
    }
}

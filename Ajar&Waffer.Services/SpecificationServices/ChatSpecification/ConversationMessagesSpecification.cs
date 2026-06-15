using Ajar_Waffer.Domain.Entities.ChatModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ChatSpecification
{
    public class ConversationMessagesSpecification : BaseSpecification<Message, int>
    {
        public ConversationMessagesSpecification(string userId1, string userId2)
            : base(m =>
                (m.SenderId == userId1 && m.ReceiverId == userId2) ||
                (m.SenderId == userId2 && m.ReceiverId == userId1))
        {
            AddInclude(m => m.Sender);
            AddInclude(m => m.Receiver);
            AddOrderBy(m => m.SentAt);
        }
    }
}

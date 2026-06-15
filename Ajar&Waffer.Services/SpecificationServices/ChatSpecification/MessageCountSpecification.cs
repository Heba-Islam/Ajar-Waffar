using Ajar_Waffer.Domain.Entities.ChatModule;
using Ajar_Waffer.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ChatSpecification
{
    public class MessageCountSpecification : BaseSpecification<Message, int>
    {
        public MessageCountSpecification(string currentUserId, ChatParams p)
            : base(m =>
                (m.SenderId == currentUserId && m.ReceiverId == p.OtherUserId) ||
                (m.SenderId == p.OtherUserId && m.ReceiverId == currentUserId))
        {
        }
    }
}

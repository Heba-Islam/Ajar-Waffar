using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared
{
    public class ChatParams
    {
        private const int MaxPageSize = 50;
        private int _pageSize = 20;

        public int PageIndex { get; set; } = 1;
        public string OtherUserId { get; set; } = null!;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
    }
}

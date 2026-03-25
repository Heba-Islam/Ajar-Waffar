using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared
{
    public record PaginatedResult<T>(
     int PageIndex,
     int PageSize,
     int TotalCount,
     IEnumerable<T> Data
     )
    {
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    };
}

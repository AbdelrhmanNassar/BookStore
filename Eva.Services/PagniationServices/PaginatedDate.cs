using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eva.Services.PagniationServices
{
    internal class PaginatedDate<T> : IPaginatedData<T>
    {
        public IQueryable<T> GetPaginatedData(IQueryable<T> Source, int PageSize, int PageNumber)
        {
         
            return Source.Skip((PageNumber-1)*PageSize).Take(PageSize);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.Pagination
{
    public class MetaData
    {
        public int TotalCount { get; set; } // عدد الاجمالي للعناصر
        public int PageSize { get; set; } // عدد العناصر في الصفحة
        public int CurrentPage { get; set; } // الصفحة الحالية
        public int TotalPages { get; set; } // اجمالي الصفحات totalcount/pagesize
        public bool HasNext => CurrentPage < TotalPages;
        public bool HasPrevious => CurrentPage > 1;
    }
}

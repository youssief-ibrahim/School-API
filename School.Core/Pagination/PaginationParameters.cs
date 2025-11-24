using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using School.Core.Helper;

namespace School.Core.Pagination
{
    public class PaginationParameters
    {
        private const int maxPageSize = 50; // الحد الاقصى لعدد العناصر في الصفحة

        private int _pageSize = 5; // القيمة الافتراضية لعدد العناصر في الصفحة
        public int PageNumber { get; set; } = 1; // الصفحة الحالية
        public int PageSize // عدد العناصر في الصفحة
        {
            get
            {
                return _pageSize; // ارجاع القيمة الحالية
            }
            set
            {
                _pageSize = (value > maxPageSize) ? maxPageSize : value; // تعيين القيمة مع التحقق من الحد الاقصى
            }
        }

        // 1. FOR SEARCHING (e.g., by name)
        public string? Search { get; set; }

        // 2. FOR ORDERING (e.g., "Name")
        public StudentOrderByEnum? OrderBy { get; set; } = StudentOrderByEnum.StudID;

        // 3. FOR ORDERING (e.g., "ASC" or "DESC")
        public OrderDirectionEnum? OrderDirection { get; set; } = OrderDirectionEnum.ASC;

    }
}

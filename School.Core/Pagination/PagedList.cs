using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.Pagination
{
    public class PagedList<T>:List<T>
    {
        public MetaData MetaData { get; set; } // بيانات وصفية عن الصفحة
        public PagedList(List<T> items, int count, int pageNumber, int pageSize) // منشئ الصفحة
        {
            MetaData = new MetaData // انشاء البيانات الوصفية
            {
                TotalCount = count,
                PageSize = pageSize,
                CurrentPage = pageNumber,
                TotalPages = (int)Math.Ceiling(count / (double)pageSize)
            };
           AddRange(items); // اضافة العناصر الى الصفحة
        }
        public static PagedList<T> ToPagedList(IQueryable<T> source, int pageNumber, int pageSize) // انشاء صفحة من مصدر بيانات
        {
            var count = source.Count(); // الاجمالي للعناصر
            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList(); // العناصر في الصفحة
            return new PagedList<T>(items, count, pageNumber, pageSize); // انشاء الصفحة
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.DTO.Department
{
    public class DepartmentDTO
    {
        public int DID { get; set; }
        public string DName { get; set; }
        public int? InsManger { get; set; }
    }
}

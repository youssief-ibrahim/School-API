using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.DTO.Subject
{
    public class SubjectDTO
    {
        public int SubID { get; set; }
        public string SubjectName { get; set; }
        public DateTime Period { get; set; }
    }
}

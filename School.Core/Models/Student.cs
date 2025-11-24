using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.Models
{
    public class Student
    {
        [Key]
        public int StudID { get; set; }

        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(500)]
        public string Phone { get; set; }

        public int DID { get; set; }

        [ForeignKey("DID")]
        [InverseProperty(nameof(Department.Students))]
        //[InverseProperty("Students")]
        public virtual Department Department { get; set; }
        [InverseProperty(nameof(StudentSubject.Student))]
        public virtual ICollection<StudentSubject> SubjectStudents { get; set; } = new HashSet<StudentSubject>();
    }
}

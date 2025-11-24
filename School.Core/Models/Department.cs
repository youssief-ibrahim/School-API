using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.Models
{
    public class Department
    {
        //public Department()
        //{
        //    Students = new HashSet<Student>();
        //    Departments = new HashSet<DepartmetSubject>();
        //}

        [Key]
        public int DID { get; set; }

        [StringLength(500)]
        public string DName { get; set; }
        public int? InsManger { get; set; } // Instructor Manage one department

        [InverseProperty(nameof(Student.Department))]  //  ==  [InverseProperty("Department")]
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();
        [InverseProperty(nameof(Instructor.Department))]
        public virtual ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();
        [InverseProperty(nameof(DepartmetSubject.Department))]
        public virtual ICollection<DepartmetSubject> SubjectDepartmets { get; set; } = new HashSet<DepartmetSubject>();
        [ForeignKey("InsManger")]
        [InverseProperty(nameof(Instructor.DepartmentManger))]
        public virtual Instructor Instructor { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.Models
{
    public class Instructor
    {
        [Key]
        public int InsId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Position { get; set; }
        public int? SupervisorId { get; set; }
        public decimal Salary { get; set; }
        public int DID { get; set; }
        [ForeignKey("DID")]
        [InverseProperty(nameof(Department.Instructors))]
        public virtual Department Department { get; set; }


        [InverseProperty(nameof(Department.Instructor))] // Instructor Manage one department
        public virtual Department DepartmentManger { get; set; }


        [ForeignKey("SupervisorId")]
        [InverseProperty(nameof(Instructor.Instructors))]
        public virtual Instructor Supervisor { get; set; }


        [InverseProperty(nameof(InstractorSubject.Instructor))]
        public virtual ICollection<InstractorSubject> SubjectInstractors { get; set; } = new HashSet<InstractorSubject>();


        [InverseProperty(nameof(Instructor.Supervisor))]
        public virtual ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();
    }
}

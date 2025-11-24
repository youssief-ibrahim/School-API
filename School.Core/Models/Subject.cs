using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.Models
{
    public class Subject
    {
        //public Subjects()
        //{
        //    StudentsSubjects = new HashSet<StudentSubject>();
        //    DepartmetsSubjects = new HashSet<DepartmetSubject>();
        //}

        [Key]
        public int SubID { get; set; }

        [StringLength(500)]
        public string SubjectName { get; set; }

        public DateTime Period { get; set; }
        [InverseProperty(nameof(StudentSubject.Subject))]
        public virtual ICollection<StudentSubject> StudentsSubjects { get; set; } = new HashSet<StudentSubject>();
        [InverseProperty(nameof(DepartmetSubject.Subject))]
        public virtual ICollection<DepartmetSubject> DepartmetsSubjects { get; set; } = new HashSet<DepartmetSubject>();
        [InverseProperty(nameof(InstractorSubject.Subject))]
        public virtual ICollection<InstractorSubject> InstractorSubjects { get; set; } = new HashSet<InstractorSubject>();
    }
}

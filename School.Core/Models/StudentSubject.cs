using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace School.Core.Models
{
    [PrimaryKey(nameof(StudID), nameof(SubID))]
    public class StudentSubject
    {
        [Key]
        public int StudID { get; set; }
        [Key]
        public int SubID { get; set; }
        public double? Grade { get; set; }

        [ForeignKey("StudID")]
        [InverseProperty(nameof(Student.SubjectStudents))]
        public virtual Student Student { get; set; }

        [ForeignKey("SubID")]
        [InverseProperty(nameof(Subject.StudentsSubjects))]
        public virtual Subject Subject { get; set; }
    }
}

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
    [PrimaryKey(nameof(InsId), nameof(SubID))]
    public class InstractorSubject
    {
        [Key]
        public int InsId { get; set; }
        [Key]
        public int SubID { get; set; }
        [ForeignKey("InsId")]
        [InverseProperty(nameof(Instructor.SubjectInstractors))]
        public virtual Instructor Instructor { get; set; }
        [ForeignKey("SubID")]
        [InverseProperty(nameof(Subject.InstractorSubjects))]
        public virtual Subject Subject { get; set; }
    }
}

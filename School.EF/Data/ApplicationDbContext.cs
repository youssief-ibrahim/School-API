using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntityFrameworkCore.EncryptColumn.Extension;
using EntityFrameworkCore.EncryptColumn.Interfaces;
using EntityFrameworkCore.EncryptColumn.Util;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using School.Core.Models;

namespace School.EF.Data
{
    public class ApplicationDbContext:IdentityDbContext<ApplicationUser>
    {
        private readonly IEncryptionProvider encryptionProvider;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            encryptionProvider=new GenerateEncryptionProvider("ca2fccba3fe24882881bc2078208936e");
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<StudentSubject> StudentsSubjects { get; set; }
        public DbSet<DepartmetSubject> DepartmetsSubjects { get; set; }
        public DbSet<InstractorSubject> InstractorsSubjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.UseEncryption(encryptionProvider);
            modelBuilder.Entity<Instructor>(c=>{
            c.HasOne(e => e.DepartmentManger)
             .WithOne(d => d.Instructor)
             .HasForeignKey<Department>(d => d.InsManger)
             .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<Department>(c => {
                c.HasOne(e => e.Instructor)
                 .WithOne(d => d.DepartmentManger)
                 .HasForeignKey<Department>(d => d.InsManger)
                 .OnDelete(DeleteBehavior.ClientSetNull);
            });

        }

    }
}

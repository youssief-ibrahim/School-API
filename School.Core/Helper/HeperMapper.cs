using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using School.Core.DTO.Department;
using School.Core.DTO.Instructor;
using School.Core.DTO.Student;
using School.Core.DTO.Subject;
using School.Core.Models;

namespace School.Core.Helper
{
    public class HeperMapper: Profile
    {
        public HeperMapper()
        {
            // Create your mapping configurations here
            // Example:
            // CreateMap<Source, Destination>();

            CreateMap<Student, StudentDTO>().ForMember(des=>des.DepartmentName,src=>src.MapFrom(src=>src.Department.DName)).ReverseMap();
            CreateMap<Student,CreateStudentDTO>().ReverseMap();
            CreateMap<UpdateStudentDTO,Student>().ReverseMap();


            CreateMap<Department, DepartmentDTO>().ReverseMap();
            CreateMap<CreateDepartmentDTO,Department>().ReverseMap();

            CreateMap<Subject, SubjectDTO>().ReverseMap();
            CreateMap<CreateSubjectDTO, Subject>().ReverseMap();

            CreateMap<Instructor, InstructorDTO>().ReverseMap();
            CreateMap<CreateInstructorDTO, Instructor>().ReverseMap();


        }
    }
}

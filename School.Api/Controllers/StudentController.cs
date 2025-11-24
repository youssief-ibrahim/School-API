using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using School.Core.Basics;
using School.Core.DTO.Student;
using School.Core.Helper;
using School.Core.IRebosatory;
using School.Core.Models;
using School.Core.Pagination;
using System.Linq.Dynamic.Core;

namespace School.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IGenericRebosatory<Student> GernStudent;
        private readonly IMapper Mapper;
        private readonly ResponseHandler responesHandler;
        private readonly IStringLocalizer<Student> localizer;
        public StudentController(IGenericRebosatory<Student> GernStudent, IMapper Mapper, ResponseHandler responesHandler, IStringLocalizer<Student> localizer)
        {
            this.GernStudent = GernStudent;
            this.Mapper = Mapper;
            this.responesHandler = responesHandler;
            this.localizer = localizer;
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var AllStudentes = await GernStudent.GetAll(s => s.Department);
            var data = Mapper.Map<List<StudentDTO>>(AllStudentes);
            return Ok(responesHandler.Success(data));
        }

        [HttpGet("Pagenatin")]
        public IActionResult GetAllPagenation([FromQuery] PaginationParameters paginationParameters)
        {
            // 1. GET THE BASE QUERY
            // (I'm assuming 'GernStudent' is your StudentRepository)
            IQueryable<Student> query = GernStudent.GetQueryable(s => s.Department);

            // 2. APPLY SEARCH (FILTERING)
            if (!string.IsNullOrEmpty(paginationParameters.Search))
            {
                var searchTerm = paginationParameters.Search.Trim().ToLower();

                // **Customize this** to search the fields you want
                query = query.Where(s =>
                    s.Name.ToLower().Contains(searchTerm) ||
                    s.Address.ToLower().Contains(searchTerm) ||
                    s.Department.DName.ToLower().Contains(searchTerm)
                );
            }

            // 3. APPLY ORDERING (SORTING) (NEW LOGIC USING ENUM)

            string sortField; // This will hold the *string* for Dynamic LINQ

            // Translate the enum to a string path
            switch (paginationParameters.OrderBy)
            {
                case StudentOrderByEnum.StudID:
                    sortField = "StudID";
                    break;
                case StudentOrderByEnum.Name:
                    sortField = "Name";
                    break;
                case StudentOrderByEnum.Address:
                    sortField = "Address";
                    break;
                case StudentOrderByEnum.Phone:
                    sortField = "Phone";
                    break;
                case StudentOrderByEnum.did:
                    sortField = "did";
                    break;
                case StudentOrderByEnum.DepartmentName:
                    sortField = "Department.DName"; // The translation is still needed here
                    break;
                default:
                    sortField = "StudID"; // Default
                    break;
            }

            // Get the sort direction string ("ASC" or "DESC")
            string sortDirection = paginationParameters.OrderDirection == OrderDirectionEnum.ASC ? "ASC" : "DESC";

            // Build the final sort expression
            string sortExpression = $"{sortField} {sortDirection}";

            query = query.OrderBy(sortExpression);

            // 4. APPLY PAGINATION
            // Now we call ToPagedList with the *final* query
            var paged = PagedList<Student>.ToPagedList(
                query,
                paginationParameters.PageNumber,
                paginationParameters.PageSize
            );


            // 5. MAP TO DTO
            var mappedData = Mapper.Map<List<StudentDTO>>(paged);
            var result = new PagedList<StudentDTO>(
                mappedData,
                paged.MetaData.TotalCount,
                paged.MetaData.CurrentPage,
                paged.MetaData.PageSize
            );

            // 6. RETURN
            return Ok(responesHandler.Success(result));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {

            var Studente = await GernStudent.GetById(s => s.StudID == id, s => s.Department);
            if (Studente == null) return NotFound(responesHandler.NotFound<Student>($"Student with id {id} not found"));
            var data = Mapper.Map<StudentDTO>(Studente);
            return Ok(responesHandler.Success(data));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStudentDTO Cdto)
        {
            if (ModelState.IsValid)
            {
                var student = Mapper.Map<Student>(Cdto);
                await GernStudent.Create(student);
                GernStudent.Save();
                var data = Mapper.Map<CreateStudentDTO>(student);
                return Ok(responesHandler.Created(data));
            }
            return BadRequest(modelState: ModelState);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Updatee(int id, [FromBody] UpdateStudentDTO Udto)
        {
            if (ModelState.IsValid)
            {
                var Student = await GernStudent.GetById(s => s.StudID == id);
                var updateid = await GernStudent.GetById(s => s.DID == Udto.DID);
                if (Student == null) return NotFound(responesHandler.NotFound<Student>($"Student with id {id} not found"));
                if (Udto.StudID != id) return BadRequest(responesHandler.BadRequestt<Student>("Shoud match id with the curent filed"));
                if (updateid == null) return NotFound(responesHandler.NotFound<Student>($"Department with id {Udto.DID} not found"));

                var student = Mapper.Map(Udto, Student); // shoud write this in update
                GernStudent.update(student);
                GernStudent.Save();
                var data = Mapper.Map<UpdateStudentDTO>(student);
                return Ok(responesHandler.Updated(data));
            }
            return BadRequest(modelState: ModelState);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleted(int id)
        {

            var Studentedto = await GernStudent.GetById(s => s.StudID == id, s => s.Department);
            if (Studentedto == null) return NotFound(responesHandler.NotFound<Student>($"Student with id {id} not found"));
            var student = Mapper.Map<Student>(Studentedto);
            GernStudent.delete(student);
            GernStudent.Save();
            var data = Mapper.Map<StudentDTO>(student);
            return Ok(responesHandler.Deleted(data));
        }
    }
}

using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using School.Core.Basics;
using School.Core.DTO.Department;
using School.Core.IRebosatory;
using School.Core.Models;

namespace School.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IGenericRebosatory<Department> GernDepart;
        private readonly IMapper Mapper;
        private readonly ResponseHandler responesHandler;
        private readonly IStringLocalizer<Department> localizer;
        public DepartmentController(IGenericRebosatory<Department> GernDepart, IMapper Mapper, ResponseHandler responesHandler, IStringLocalizer<Department> localizer)
        {
            this.GernDepart = GernDepart;
            this.Mapper = Mapper;
            this.responesHandler = responesHandler;
            this.localizer = localizer;
        }

        [HttpGet]
        public async Task<IActionResult> Getall()
        {
            var res = await GernDepart.GetAll(s => s.Instructor);
            var data = Mapper.Map<List<DepartmentDTO>>(res);
            return Ok(responesHandler.Success(data));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {

            var department = await GernDepart.GetById(s => s.DID == id, s => s.Instructor);
            if (department == null) return NotFound(responesHandler.NotFound<Student>($"Department with id {id} not found"));
            var data = Mapper.Map<DepartmentDTO>(department);
            return Ok(responesHandler.Success(data));
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDepartmentDTO Cdto)
        {
            if (ModelState.IsValid)
            {
                var department = Mapper.Map<Department>(Cdto); // createdto to department
                if (department.InsManger != null)
                {
                    int managerId = department.InsManger.Value;


                    var instructor = await GernDepart.checkId(managerId);
                    if (instructor == null)
                    {
                        return BadRequest($"Instructor with ID {managerId} does NOT exist.");
                    }

                    var alreadyManager = await GernDepart.IsAlreadyManager(managerId);
                    if (alreadyManager)
                    {
                        return BadRequest($"Instructor with ID {managerId} is already assigned as a department manager.");
                    }
                }
                await GernDepart.Create(department);
                GernDepart.Save();
                var data = Mapper.Map<DepartmentDTO>(department);
                return Ok(responesHandler.Created(data));
            }
            return BadRequest(modelState: ModelState);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DepartmentDTO Udto)
        {
            if (ModelState.IsValid)
            {
                var department = await GernDepart.GetById(s => s.DID == id);
                var alreadyManager = await GernDepart.IsAlreadyManager(Udto.InsManger.Value);
                var instructor = await GernDepart.checkId(Udto.InsManger.Value);

                if (department == null) return NotFound(responesHandler.NotFound<Department>($"Department with id {id} not found"));
                if (Udto.DID != id) return BadRequest(responesHandler.BadRequestt<Student>("Shoud match id with the curent filed"));
                if (alreadyManager) return BadRequest($"Instructor with ID {Udto.InsManger} is already assigned as a department manager.");
                if (instructor == null) return BadRequest($"Instructor with ID {Udto.InsManger} does NOT exist.");
                Mapper.Map(Udto, department);
                GernDepart.update(department);
                GernDepart.Save();
                var data = Mapper.Map<DepartmentDTO>(department);
                return Ok(responesHandler.Success(data));
            }
            return BadRequest(modelState: ModelState);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await GernDepart.GetById(s => s.DID == id);
            if (department == null) return NotFound(responesHandler.NotFound<Department>($"Department with id {id} not found"));
            GernDepart.delete(department);
            GernDepart.Save();
            var data = Mapper.Map<DepartmentDTO>(department);
            return Ok(responesHandler.Deleted(data));
        }
    }
}

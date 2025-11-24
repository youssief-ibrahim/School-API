using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using School.Core.Basics;
using School.Core.DTO.Instructor;
using School.Core.IRebosatory;
using School.Core.Models;

namespace School.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorController : ControllerBase
    {
        private readonly IGenericRebosatory<Instructor> GernInstractor;
        private readonly IGenericRebosatory<Department> GernDepartment;
        private readonly IMapper Mapper;
        private readonly ResponseHandler responesHandler;
        private readonly IStringLocalizer<Instructor> localizer;
        public InstructorController(IGenericRebosatory<Instructor> GernInstractor, IMapper Mapper, ResponseHandler responesHandler, IStringLocalizer<Instructor> localizer, IGenericRebosatory<Department> gernDepartment)
        {
            this.GernInstractor = GernInstractor;
            this.GernDepartment = gernDepartment;
            this.Mapper = Mapper;
            this.responesHandler = responesHandler;
            this.localizer = localizer;
        }

        [HttpGet]
        public async Task<IActionResult> Getall()
        {
            var res = await GernInstractor.GetAll();
            var data = Mapper.Map<List<InstructorDTO>>(res);
            return Ok(responesHandler.Success(data));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {

            var instructor = await GernInstractor.GetById(s => s.InsId == id);
            if (instructor == null) return NotFound(responesHandler.NotFound<Instructor>($"Instructor with id {id} not found"));
            var data = Mapper.Map<InstructorDTO>(instructor);
            return Ok(responesHandler.Success(data));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateInstructorDTO Cdto)
        {
            if (ModelState.IsValid)
            {
                var instructor = Mapper.Map<Instructor>(Cdto); // createdto to Instructor
                var updateid = await GernInstractor.GetById(s => s.DID == Cdto.DID);
                if (instructor.SupervisorId != null)
                {
                    var supervisorid = await GernInstractor.checkId(instructor.SupervisorId.Value);
                    if (supervisorid == null)
                    {
                        return NotFound(responesHandler.NotFound<Instructor>($"Instructor with ID {instructor.SupervisorId.Value} does NOT exist."));
                    }
                }
                if (updateid == null) return NotFound(responesHandler.NotFound<Instructor>($"Department with ID {Cdto.DID} does NOT exist."));
                await GernInstractor.Create(instructor);
                GernInstractor.Save();
                var data = Mapper.Map<InstructorDTO>(instructor);
                return Ok(responesHandler.Success(data));
            }
            return BadRequest(modelState: ModelState);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Updatee(int id, [FromBody] InstructorDTO Udto)
        {
            if (ModelState.IsValid)
            {
                var instructor = await GernInstractor.GetById(s => s.InsId == id);
                if (instructor == null) return NotFound(responesHandler.NotFound<Instructor>($"Instructor with id {id} not found"));
                var updateid = await GernInstractor.GetById(s => s.DID == Udto.DID);
                if (Udto.SupervisorId != null)
                {
                    var supervisorid = await GernInstractor.checkId(Udto.SupervisorId.Value);
                    if (supervisorid == null)
                    {
                        return NotFound(responesHandler.NotFound<Instructor>($"Instructor with ID {Udto.SupervisorId.Value} does NOT exist."));
                    }
                }
                if (updateid == null) return NotFound(responesHandler.NotFound<Instructor>($"Department with ID {Udto.DID} does NOT exist."));
                if (Udto.InsId != id) return BadRequest(responesHandler.BadRequestt<Instructor>("Shoud match id with the curent filed"));
                Mapper.Map(Udto, instructor);
                GernInstractor.update(instructor);
                GernInstractor.Save();
                var data = Mapper.Map<InstructorDTO>(instructor);
                return Ok(responesHandler.Success(data));
            }
            return BadRequest(modelState: ModelState);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var instructor = await GernInstractor.GetById(s => s.InsId == id);
            if (instructor == null) return NotFound(responesHandler.NotFound<Instructor>($"Instructor with id {id} not found"));
            // 2) Get departments where this instructor is manager
            var departments = await GernDepartment.FindAll(d => d.InsManger == id);

            // 3) Set InsManger = null for each department
            foreach (var dep in departments)
            {
                dep.InsManger = null;
            }

            // 4) Save changes for departments
            GernDepartment.Save();

            // 5) Delete instructor
            GernInstractor.delete(instructor);
            GernInstractor.Save();

            // 6) Return mapped response
            var data = Mapper.Map<InstructorDTO>(instructor);
            return Ok(responesHandler.Deleted(data));
        }
    }
}

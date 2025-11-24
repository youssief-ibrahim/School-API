using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using School.Core.Basics;
using School.Core.DTO.Subject;
using School.Core.IRebosatory;
using School.Core.Models;

namespace School.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly IGenericRebosatory<Subject> GernSubject;
        private readonly IMapper Mapper;
        private readonly ResponseHandler responesHandler;
        private readonly IStringLocalizer<Subject> localizer;
        public SubjectController(IGenericRebosatory<Subject> GernSubject, IMapper Mapper, ResponseHandler responesHandler, IStringLocalizer<Subject> localizer)
        {
            this.GernSubject = GernSubject;
            this.Mapper = Mapper;
            this.responesHandler = responesHandler;
            this.localizer = localizer;
        }

        [HttpGet]
        [Authorize(Roles ="User")]
        [Authorize(Roles ="Admin")]
        [Authorize(Roles ="Super")]  
        [Authorize(Roles = "Normalizing")]  
        public async Task<IActionResult> Getall()
        {
            var res = await GernSubject.GetAll();
            var data = Mapper.Map<List<SubjectDTO>>(res);
            return Ok(responesHandler.Success(data));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {

            var department = await GernSubject.GetById(s => s.SubID == id);
            if (department == null) return NotFound(responesHandler.NotFound<Subject>($"Department with id {id} not found"));
            var data = Mapper.Map<SubjectDTO>(department);
            return Ok(responesHandler.Success(data));
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSubjectDTO Cdto)
        {
            if (ModelState.IsValid)
            {
                var subject = Mapper.Map<Subject>(Cdto); // createdto to subject
                await GernSubject.Create(subject);
                GernSubject.Save();
                var data = Mapper.Map<SubjectDTO>(subject);
                return Ok(responesHandler.Success(data));
            }
            return BadRequest(modelState: ModelState);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SubjectDTO Cdto)
        {
            if (ModelState.IsValid)
            {
                var subject = await GernSubject.GetById(s => s.SubID == id);
                if (subject == null) return NotFound(responesHandler.NotFound<Subject>($"Subject with id {id} not found"));
                if (Cdto.SubID != id) return BadRequest(responesHandler.BadRequestt<Subject>("Shoud match id with the curent filed"));
                Mapper.Map(Cdto, subject); // createdto to subject
                GernSubject.update(subject);
                GernSubject.Save();
                var data = Mapper.Map<SubjectDTO>(subject);
                return Ok(responesHandler.Updated(data));
            }
            return BadRequest(modelState: ModelState);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var subject = await GernSubject.GetById(s => s.SubID == id);
            if (subject == null) return NotFound(responesHandler.NotFound<Subject>($"Subject with id {id} not found"));
            GernSubject.delete(subject);
            GernSubject.Save();
            return Ok(responesHandler.Deleted(subject));
        }
    }
}

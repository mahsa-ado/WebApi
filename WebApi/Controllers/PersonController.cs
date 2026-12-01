using Microsoft.AspNetCore.Mvc;
using WebApi.ApplicationServices.Contracts;
using WebApi.ApplicationServices.Dtos.PersonDtos;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonApplicationService _personApplicationService;
        #region [- Ctor -]
        public PersonController(IPersonApplicationService personApplicationService)
        {
            _personApplicationService = personApplicationService;
        }
        #endregion

        #region [- Post() -]
        [HttpPost(Name = "Person")]
        public async Task<IActionResult> Post([FromBody] PostPersonDto postPersonDto)
        {
            if (postPersonDto != null)
            {

                await _personApplicationService.Post(postPersonDto);
                return Ok(new { message = "Person created successfully" });

            }
            return BadRequest(new { message = " creation failed" });

        } 
        #endregion

        #region [- Delete() -]
        [HttpDelete(Name = "Person")]
        public async Task<IActionResult> Delete([FromBody] DeletePersonDto deletePersonDto)
        {
            if (deletePersonDto != null)
            {
                await _personApplicationService.Delete(deletePersonDto);
                return Ok(new { message = "Person deleted successfully" });

            }
            return BadRequest(new { message = "Operation failed" });

        } 
        #endregion

        #region [- Put() -] 
        [HttpPut(Name = "Person")]
        public async Task<IActionResult> Put([FromBody] PutPersonDto putPersonDto)
        {
            if (putPersonDto != null)
            {
                await _personApplicationService.Put(putPersonDto);
                return Ok(new { message = "Person updated successfully" });

            }
            return BadRequest(new { message = "Operation failed" });

        } 
        #endregion

        #region [- Get() -]
        [HttpGet(Name = "Person")]
        public async Task<IActionResult> Get()
        {
            var result = await _personApplicationService.GetAllPerson();
            return Ok( new { message = " person is valid" , result = result});
        } 
        #endregion
    }
}

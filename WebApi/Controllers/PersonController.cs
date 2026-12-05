using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebApi.ApplicationServices.Contracts;
using WebApi.ApplicationServices.Dtos.PersonDtos;
using WebApi.ResponseFramework;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonApplicationService _personApplicationService;

        #region [- Ctor() -]
        public PersonController(IPersonApplicationService personApplicationService)
        {
            _personApplicationService = personApplicationService;
        }
        #endregion

        #region [- PostPerson() -]
        [HttpPost(Name = "PostPerson")]
        public async Task<IActionResult> PostPerson([FromBody] PostPersonDto postPersonDto)
        {
            if (postPersonDto != null)
            {
                await _personApplicationService.Post(postPersonDto);
                var response = new Response<object?>(
                    result: null,
                    isSuccessful: true,
                    message: "Person created successfully",
                    errorMessage: null,
                    httpStatusCode: HttpStatusCode.OK);
                return StatusCode((int)response.HttpStatusCode, response);
            }

            var errorResponse = new Response<object?>(
                errorMessage: "Operation failed",
                statusCode: HttpStatusCode.BadRequest);
            return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
        }
        #endregion

        #region [- DeletePerson() -]
        [HttpDelete(Name = "DeletePerson")]
        public async Task<IActionResult> DeletePerson([FromBody] DeletePersonDto deletePersonDto)
        {
            if (deletePersonDto != null)
            {
                await _personApplicationService.Delete(deletePersonDto);
                var response = new Response<object?>(
                    result: null,
                    isSuccessful: true,
                    message: "Person deleted successfully",
                    errorMessage: null,
                    httpStatusCode: HttpStatusCode.OK);
                return StatusCode((int)response.HttpStatusCode, response);
            }

            var errorResponse = new Response<object?>(
                errorMessage: "Operation failed",
                statusCode: HttpStatusCode.BadRequest);
            return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
        }
        #endregion

        #region [- PutPerson() -]
        [HttpPut(Name = "PutPerson")]
        public async Task<IActionResult> PutPerson([FromBody] PutPersonDto putPersonDto)
        {
            if (putPersonDto != null)
            {
                await _personApplicationService.Put(putPersonDto);
                var response = new Response<object?>(
                    result: null,
                    isSuccessful: true,
                    message: "valid Person",
                    errorMessage: null,
                    httpStatusCode: HttpStatusCode.OK);
                return StatusCode((int)response.HttpStatusCode, response);
            }

            var errorResponse = new Response<object?>(errorMessage: "Invalid Person");
            return StatusCode((int)errorResponse.HttpStatusCode, errorResponse);
        }
        #endregion

        #region [- GetAllPerson() -]
        [HttpGet(Name = "GetAllPerson")]
        public async Task<IActionResult> GetAllPerson()
        {
            var result = await _personApplicationService.GetAllPerson();
            var response = new Response<List<GetPersonDto?>>(result);
            return StatusCode((int)response.HttpStatusCode, response);
        }
        #endregion

        #region [- GetByIdPerson() -]
        [HttpGet("{id:guid}", Name = "GetPersonById")]
        public async Task<IActionResult> GetByIdPerson([FromRoute] Guid id)
        {
            var dto = new GetPersonByIdDto { Id = id };
            var result = await _personApplicationService.GetPersonById(dto);

            var response = new Response<PutPersonDto?>(result);
            return StatusCode((int)response.HttpStatusCode, response);
        }

        #endregion
    }
}
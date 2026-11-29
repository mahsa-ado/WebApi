using WebApi.ApplicationServices.Dtos.PersonDtos;

namespace WebApi.ApplicationServices.Contracts
{
    public interface IPesonApplicationService
    {
        Task Post(PostPersonDto postPersonDto);
        Task Delete(GetPersonByIdDto getPersonByIdDto);
        Task Put(PutPersonDto putPersonDto);
        Task <DetailPersonDto> GetPersonDetail(GetPersonByIdDto getPersonByIdDto);
        Task<List<GetPersonDto?>> GetAllPerson();
        Task <PutPersonDto> GetPersonById(GetPersonByIdDto getPersonByIdDto);

    }
}

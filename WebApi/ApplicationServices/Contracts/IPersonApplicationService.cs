using WebApi.ApplicationServices.Dtos.PersonDtos;

namespace WebApi.ApplicationServices.Contracts
{
    public interface IPersonApplicationService
    {
        #region [- Post() -]
        Task Post(PostPersonDto postPersonDto);
        #endregion

        #region [- Delete() -]
        Task Delete(DeletePersonDto deletePersonDto);
        #endregion

        #region [- Put() -]
        Task Put(PutPersonDto putPersonDto);
        #endregion

        #region [- GetPersonDetail() -]
        //Task <DetailPersonDto?> GetPersonDetail(GetPersonByIdDto getPersonByIdDto);
        #endregion

        #region [- GetAllPerson() -]
        Task<List<GetPersonDto?>> GetAllPerson();
        #endregion

        #region [- GetPersonById() -]
        Task<PutPersonDto> GetPersonById(GetPersonByIdDto getPersonByIdDto);
        #endregion
    }
}

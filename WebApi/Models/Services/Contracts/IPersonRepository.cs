using Microsoft.EntityFrameworkCore;
using WebApi.ApplicationServices.Dtos.PersonDtos;
using WebApi.Models.DomainModels.PersonAggregates;

namespace WebApi.Models.Services.Contracts
{
    public interface IPersonRepository
    {
        #region [- Update() -]
        Task Update(Person person);
        #endregion

        #region [- Delete() -]
        Task Delete(Person person)  ;
        #endregion

        #region [- Insert() -]
        Task Insert(Person person)  ;
        #endregion

        #region [- SelectAllPerson() -]
        Task <List<Person>>SelectAllPerson();
        #endregion

        #region [- SelectPersonById() -]
        Task<Person?> SelectPersonById(GetPersonByIdDto getPersonByIdDto);
        #endregion
    }
}

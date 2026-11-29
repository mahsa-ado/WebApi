using Microsoft.EntityFrameworkCore;
using WebApi.ApplicationServices.Dtos.PersonDtos;
using WebApi.Models.DomainModels.PersonAggregates;

namespace WebApi.Models.Services.Contracts
{
    public interface IPersonRepository
    {
        Task Update(Person person);
        Task Delete(Person person)  ;
        Task Insert(Person person)  ;
        Task <List<Person>>SelectAllPerson();
        Task<Person?> SelectPrsonById(GetPersonByIdDto getPersonByIdDto);
    }
}

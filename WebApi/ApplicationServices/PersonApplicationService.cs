using WebApi.ApplicationServices.Dtos.PersonDtos;
using WebApi.ApplicationServices.Contracts;
using WebApi.Models.Services.Contracts;
using WebApi.Models.DomainModels.PersonAggregates;
using Microsoft.AspNetCore.Http.HttpResults;
namespace WebApi.ApplicationServices
{
    public class PersonApplicationService:IPersonApplicationService
    {
        private readonly IPersonRepository _personRepository;
        #region [- Ctor -]
        public PersonApplicationService(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }
        #endregion

        #region [- Post() -]
        public async Task Post(PostPersonDto postPersonDto)
        {
            if (postPersonDto == null)
            {
                return;
            }
            var person = new Person()
            {
                Id = postPersonDto.Id,
                FirstName = postPersonDto.FirstName,
                LastName = postPersonDto.LastName,
                Age = postPersonDto.Age,

            };
            await _personRepository.Insert(person);
        } 
        #endregion

        #region [- Delete() -]
        public async Task Delete(DeletePersonDto deletePersonDto)
        {
            if (deletePersonDto == null)
            {
                return;
            }
            var person = new Person()
            {
                Id = deletePersonDto.Id,
            };
            await _personRepository.Delete(person);
        } 
        #endregion

        #region [- Put() -]
        public async Task Put(PutPersonDto putPersonDto)
        {
            if (putPersonDto == null)
            {
                return;
            }
            var person = new Person()
            {
                Id = putPersonDto.Id,
                FirstName = putPersonDto.FirstName,
                LastName = putPersonDto.LastName,
                Age = putPersonDto.Age,
            };
            await _personRepository.Update(person);
        } 
        #endregion

        #region [- GetPersonDetail() -]
        //public async Task<DetailPersonDto?> GetPersonDetail(GetPersonByIdDto getPersonByIdDto)
        //{
        //    var person = await _personRepository.SelectPrsonById(getPersonByIdDto);
        //    if (person == null)
        //    {
        //        return null;
        //    }
        //    var detailperson = new DetailPersonDto
        //    {
        //        Id = person.Id,
        //        FirstName = person.FirstName,
        //        LastName = person.LastName,
        //        Age = person.Age,
        //    };
        //    return detailperson;
        //} 
        #endregion

        #region [- GetAllPerson() -]
        public async Task<List<GetPersonDto?>> GetAllPerson()
        {
            var persons = await _personRepository.SelectAllPerson();
            var personsList = new List<GetPersonDto>();
            foreach (var person in persons)
            {
                if (person == null)
                {
                    return null;
                }
                var getAllPerson = new GetPersonDto
                {
                    Id = person.Id,
                    FirstName = person.FirstName,
                    LastName = person.LastName,
                    Age = person.Age,

                };
                personsList.Add(getAllPerson);
            }
            return personsList;

        } 
        #endregion

        #region [- GetPersonById() -]
        public async Task<PutPersonDto> GetPersonById(GetPersonByIdDto getPersonByIdDto)
        {
            var person = await _personRepository.SelectPersonById(getPersonByIdDto);
            if (person == null)
            {
                return null;
            }
            var putPerson = new PutPersonDto
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName,
                Age = person.Age,
            };
            return putPerson;
        }

        #endregion
    }
}

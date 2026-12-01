
using Microsoft.EntityFrameworkCore;
using WebApi.ApplicationServices.Dtos.PersonDtos;
using WebApi.Models.DomainModels.PersonAggregates;
using WebApi.Models.Services.Contracts;

namespace WebApi.Models.Services.Repositories
{
    public class PersonRepository:IPersonRepository
    {
        private readonly ProjectDbContext _projectDbContext;
        #region [- Ctor -]
        public PersonRepository(ProjectDbContext projectDbContext)
        {
            _projectDbContext = projectDbContext;
        } 
        #endregion

        #region [- Update() -]
        public async Task Update(Person person)
        {
            try
            {
                _projectDbContext.Update(person);
                 await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception )
            {
                throw;
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task Delete(Person person)
        {
            try
            {
                _projectDbContext.Remove(person);
                await _projectDbContext.SaveChangesAsync();
            }
            catch(Exception )
            {
                throw;
            }

        }
        #endregion

        #region [- Insert() -]
        public async Task Insert(Person person)
        {
            try
            {
                _projectDbContext.Add(person);
                await _projectDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

        }
        #endregion

        #region [- SelectAllPerson() -]
        public async Task<List<Person>> SelectAllPerson()
        {
            try
            {
                return await _projectDbContext.Person.ToListAsync();
            }
            catch( Exception ) 
            {
                throw;
            }
        }
        #endregion

        #region [- SelectPrsonById() -]
        public async Task<Person?> SelectPrsonById(GetPersonByIdDto getPersonByIdDto)
        {
            try
            {
                return await _projectDbContext.Person.FindAsync(getPersonByIdDto.Id);
               
            }
            catch
            {
                throw;
            }
        }
        #endregion
    }
}

using ApplicationService.Dtos.PersonDtos;
using Model.DomainModels;
using Model.ServiceModels;
using System.Collections.Generic;

namespace ApplicationService.Services
{
    public class PersonApplicationService
    {
        private readonly PersonServiceModel _personServiceModel;

        public PersonApplicationService()
        {
            _personServiceModel = new PersonServiceModel();
        }

        #region [GetAll]
        public List<GetPersonDto> GetAll()
        {
            var persons = _personServiceModel.SelectAll();
            var getPersonDtos = new List<GetPersonDto>();

            foreach (var item in persons)
            {
                var dto = new GetPersonDto()
                {
                    Id = item.Id,
                    FirstName = item.FirstName,
                    LastName = item.LastName
                };

                getPersonDtos.Add(dto);
            }

            return getPersonDtos;
        }
        #endregion

        #region [Post]
        public void Post(PostPersonDto PostPersonDto)
        {
            var person = new Person()
            {
                FirstName = PostPersonDto.FirstName,
                LastName = PostPersonDto.LastName
            };

            _personServiceModel.Insert(person);
        }
        #endregion

        #region [Delete]
        public void Delete(List<DeletePersonDto> DeletePersonDtos)
        {
            var persons = new List<Person>();

            foreach (var item in DeletePersonDtos)
            {
                var person = new Person()
                {
                    Id = item.Id
                };

                persons.Add(person);
            }

            _personServiceModel.Delete(persons);
        }
        #endregion

        #region [Put]
        public void Put(PutPersonDto OldPersonDto, PutPersonDto NewPersonDto)
        {
            var OldPerson = new Person()
            {
                Id = OldPersonDto.Id,
                FirstName = OldPersonDto.FirstName,
                LastName = OldPersonDto.LastName
            };

            var NewPerson = new Person()
            {
                Id = NewPersonDto.Id,
                FirstName = NewPersonDto.FirstName,
                LastName = NewPersonDto.LastName
            };

            _personServiceModel.Update(OldPerson, NewPerson);
        }
        #endregion
    }
}



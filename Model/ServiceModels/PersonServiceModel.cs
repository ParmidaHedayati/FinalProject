using Model.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Model.ServiceModels
{
    public class PersonServiceModel
    {
        #region [Select All]
        public List<Person> SelectAll()
        {
            using (var context = new ProjectDbContext())
            {
                try
                {
                    var persons = context.Person.ToList();
                    return persons;
                }
                catch (Exception)
                {
                    throw;
                }
                finally { }
            }
        }
        #endregion

        #region [Insert]
        public void Insert(Person person)
        {
            using (var context = new ProjectDbContext())
            {
                try
                {
                    context.Person.Add(person);
                    context.SaveChanges();
                }
                catch (Exception)
                {
                    throw;
                }
                finally { }
            }
        }
        #endregion

        #region [Delete]
        public void Delete(List<Person> Persons)
        {
            using (var context = new ProjectDbContext())
            {
                try
                {
                    foreach (var person in Persons)
                    {
                        var TempPerson = context.Person.Find(person.Id);

                        if (TempPerson != null)
                        {
                            context.Person.Remove(TempPerson);
                        }
                    }

                    context.SaveChanges();
                }
                catch (Exception)
                {
                    throw;
                }
                finally { }
            }
        }
        #endregion

        #region [Update]
        public void Update(Person OldPerson, Person NewPerson)
        {
            using (var context = new ProjectDbContext())
            {
                try
                {
                    var TempPerson = context.Person.Find(OldPerson.Id);

                    if (TempPerson != null)
                    {
                        TempPerson.FirstName = NewPerson.FirstName;
                        TempPerson.LastName = NewPerson.LastName;
                        context.SaveChanges();
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally { }
            }
        }
        #endregion
    }
}


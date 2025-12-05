using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamrinGridView
{
    internal class PersonManagement
    {
        private static List<Person> persons;
        public PersonManagement()
        {
            if(persons==null)
            {
                persons = new List<Person>();
            }

        }
        public IReadOnlyList<Person> InserPerson()
        {
            return persons;
        }

        internal void Add(Person person)
        {
            persons.Add(person);
        }
        public void RemovePerson(Person person)
        {
            persons.Remove(person);
        }
    }
}

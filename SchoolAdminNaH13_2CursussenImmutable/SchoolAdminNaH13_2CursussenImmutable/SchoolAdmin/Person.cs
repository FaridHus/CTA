using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolAdmin
{
    internal class Person
    {

        private string name;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        private DateTime birthDate;

        public DateTime BirthDate
        {
            get { return birthDate; }
            set { birthDate = value; }
        }

        private uint id;

        public uint Id
        {
            get { return id; }
            set { id = value; }
        }

        public int Age
        {
            get
            {
                DateTime now = DateTime.Now;
                int numberOfYears = now.Year - this.Birthdate.Year;
                if (now.Month < this.Birthdate.Month || now.Month == this.Birthdate.Month && now.Day < this.Birthdate.Day)
                {
                    numberOfYears--;
                }
                return numberOfYears;
            }
        }
        private static uint maxId = 1;

        private static List<Person> allPersons = new List<Person>();
        public static ImmutableList<Person> Allperson
        {
            get { return allPersons.ToImmutableList<Person>(); }
        }

        //public string Name;
        //public DateTime Birthdate;
        //public uint StudentNumber;
        //private List<CourseRegistration> courseRegistrations = new List<CourseRegistration>();
        //public static uint StudentCounter = 1;
    }
}

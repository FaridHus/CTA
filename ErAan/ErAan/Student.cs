using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErAan
{
    internal class Student
    {
        public string name;
        public DateTime Birthdate;
        public uint StudentNumber;
        private List<string> courses = new List<string>();
        public static uint StudentCounter = 1;
        public string GenerateNameCard()
        {
            return name + " (STUDENT)";
        }
        public byte DetermineWorkLoad()
        {
            int many = courses.Count;
            int answer = many * 10;
            return (byte)answer;
        }
        public void RegisterForCourse(string course)
        {
            if (!courses.Contains(course))
            {
                courses.Add(course);
            }
            else
            {
                Console.WriteLine($"{course} is al toegevoegd.");
            }
        }
    }
}

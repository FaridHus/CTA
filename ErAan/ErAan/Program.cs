using System.Xml;
using System.Xml.Serialization;

namespace ErAan
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Student s1 = new Student();
            Student s2 = new Student();

            s1.name = "Said Aziz";
            s2.name = "Mieke Vermeulen";

            s1.Birthdate = new DateTime(2000, 06, 01);
            s2.Birthdate = new DateTime(1998, 01, 01);

            s1.StudentNumber = 1;
            s2.StudentNumber = 2;

            s1.RegisterForCourse("programmeren");
            s1.RegisterForCourse("Databanken");
            s2.RegisterForCourse("Communicatie");

            Console.WriteLine("Wat wil je doen? \n1. Demonstreer studenten uitvoeren \n:");
            int choice = Convert.ToInt32(Console.ReadLine());

            if(choice == 1)
            {
                Console.WriteLine($"{s1.GenerateNameCard()}\n {s1.DetermineWorkLoad()}");
                Console.WriteLine($"{s2.GenerateNameCard()}\n {s2.DetermineWorkLoad()}");
            }
        }
    }
}

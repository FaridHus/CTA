using System.Threading.Channels;

namespace PostOffice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool continueWithLoop;
            do
            {
                List<RegisteredLetter> letters = new List<RegisteredLetter>();
                Console.WriteLine("Wil je een brief toevoegen? (ja/nee): ");
                string input = Console.ReadLine();
                if (input == "ja")
                {
                    Console.WriteLine("1. standaard");
                    Console.WriteLine("2. internationaal");

                    int choice = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Hoe ver moet deze brief gaan?: ");
                    int distance = Convert.ToInt32(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            RegisteredLetter rl = new RegisteredLetter();
                            break;
                        case 2:
                            var irl = new InternationalRegisteredLetter();
                            irl.Distance = distance;
                            letters.Add(irl);
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    continueWithLoop = false;
                }
            } while (continueWithLoop);
        }
    }
}

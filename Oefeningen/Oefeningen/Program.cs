using System;
using System.IO;
namespace Oefeningen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] test = File.ReadAllLines("personen.csv");

            for(int i = 0; i < test.Length; i++)
            {
                Console.WriteLine(test[i]);
                Console.WriteLine("----------------");
            }
        }
    }
}

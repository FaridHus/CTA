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
                string[] kolommen = test[i].Split(',');
                Console.WriteLine(kolommen[0]);
                Console.WriteLine("----------------");
            }
        }
    }
}

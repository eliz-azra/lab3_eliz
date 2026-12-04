using System;

namespace Lab3Uml
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Lab 3 - Pet Manager ===");
            PrintSeparator();

            
            Pet pet1 = new Pet("Milo", "Cat", 2020, 4.5, true);
            pet1.ShowPetInfo();
            PrintSeparator();

            
            Pet pet2 = new Pet();

            
            Console.Write("Enter your pet's name: ");
            pet2.Name = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter the species: ");
            pet2.Species = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter the birth year: ");
            pet2.BirthYear = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter the weight in kg: ");
            pet2.WeightKg = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("Is your pet vaccinated? (yes/no): ");
            string answer = Console.ReadLine() ?? "no";
            pet2.IsVaccinated = answer.ToLower() == "yes";

            PrintSeparator();
            pet2.ShowPetInfo();
            PrintSeparator();
        }

        // Static method: called directly from Main(), without creating an object
        static void PrintSeparator()
        {
            Console.WriteLine("-----------------------------");
        }
    }
}
using System;

namespace Lab3Uml
{
    public class Pet
    {
        private string _name = string.Empty;
        private string _species = string.Empty;
        private int _birthYear;
        private double _weightKg;
        private bool _isVaccinated;

        public string Name{
            get => _name;
            set => _name = value;
        }

        public string Species{
            get => _species;
            set => _species = value;
        }

        public int BirthYear{
            get => _birthYear;
            set => _birthYear = value;
        }

        public double WeightKg{
            get => _weightKg;
            set => _weightKg = value;
        }

        public bool IsVaccinated{
            get => _isVaccinated;
            set => _isVaccinated = value;
        }

        
        public Pet(string name, string species, int birthYear, double weightKg, bool isVaccinated)
        {
            Name = name;
            Species = species;
            BirthYear = birthYear;
            WeightKg = weightKg;
            IsVaccinated = isVaccinated;
        }

        
        public Pet()
        {
        }

        
        private double CalculateDailyFoodGrams()
        {
            return _weightKg * 30;
        }

        
        public string GetVaccinationStatus()
        {
            if (_isVaccinated)
            {
                return "Up to date";
            }
            else
            {
                return "Not vaccinated";
            }
        }

        public void ShowPetInfo()
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Species: " + Species);
            Console.WriteLine("Birth year: " + BirthYear);
            Console.WriteLine("Weight: " + WeightKg + " kg");
            Console.WriteLine("Vaccination: " + GetVaccinationStatus());
            Console.WriteLine("Daily food: " + CalculateDailyFoodGrams() + " g");
        }



    }
}
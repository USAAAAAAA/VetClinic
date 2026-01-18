using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VetClinic
{
    public class Cat : IAnimal
    {

        public Cat(string name, DateTime birthday, string breed, string medicalHistory, double weight, string color,  string favouriteToy)
        {
            Name = name;
            Birthday = birthday;
            Breed = breed;
            Weight = weight;
            MedicalHistory = medicalHistory;
            Color = color;
            FavouriteToy = favouriteToy;
            Status = Status.NotAdopted;
        }
        public string Name { get; set; }
        public DateTime Birthday { get; set; }
        public string Breed { get; set; }
        public double Weight { get; set; }
        public string MedicalHistory { get; set; }
        public string Color { get; set; }
        public string Image { get; set; }
        public string FavouriteToy { get; set; }
        public Status Status { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace VetClinic
{
    public partial class Form1 : Form
    {
        private readonly List<IAnimal> animals = new()
        {
            new Dog("Buddy", new DateTime(2019, 3, 22), "Labrador", "Vaccinated", 30, "Black"),
            new Cat("Fluffy", new DateTime(2018, 5, 15), "Persian", "Regularcheckups", 4.5, "Golden", "Feather wand")
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void LoadAllPets()
        {
            listView1.Items.Clear();
            foreach (var animal in animals)
            {
                this.listView1.Items.Add(animal.Name, animal.GetType() == typeof(Cat) ? 1 : 0);
            }
        }

        private void ListViewPetsMouseClick(object sender, MouseEventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            IAnimal selectedAnimal = animals[this.listView1.SelectedItems[0].Index];

            if (selectedAnimal != null)
            {
                using PetDetailsForm detailsForm = new PetDetailsForm(selectedAnimal);
                detailsForm.ShowDialog();
            }
        }

        private void OnLoad(object sender, EventArgs e)
        {
            LoadAllPets();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            Form form = new New_Pet(AddAnimal);
            form.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

     
        public void AddAnimal(IAnimal animal)
        {
            animals.Add(animal);
            LoadAllPets();
        }
    }
}

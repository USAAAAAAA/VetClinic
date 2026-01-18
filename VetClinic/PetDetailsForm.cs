using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace VetClinic
{
    public partial class PetDetailsForm : Form
    {
        private IAnimal currentAnimal;

        public PetDetailsForm(IAnimal animal)
        {
            InitializeComponent();
            currentAnimal = animal ?? throw new ArgumentNullException(nameof(animal));
            LoadAnimalDetails();
        }

        private void LoadAnimalDetails()
        {
            name.Text = currentAnimal.Name;
            type.Text = currentAnimal.GetType().Name;
            birthday.Value = currentAnimal.Birthday;
            breed.Text = currentAnimal.Breed;
            medicalH.Text = currentAnimal.MedicalHistory;
            weight.Text = currentAnimal.Weight.ToString();
            color.Text = currentAnimal.Color;

            
            if (currentAnimal is Cat cat)
            {
                favouriteToy.Text = cat.FavouriteToy;
                favouriteToy.Visible = true;
               
                label7.Visible = true;
            }
            else
            {
                favouriteToy.Text = string.Empty;
                favouriteToy.Visible = false;
                label7.Visible = false;
            }

            status.Text = currentAnimal.Status.ToString();

          
            button1.Enabled = currentAnimal.Status != Status.Adopted;

            
            var imagePath = currentAnimal.Image;
            if (string.IsNullOrWhiteSpace(imagePath))
                imagePath = FindImagePathForName(currentAnimal.Name);

            if (!string.IsNullOrWhiteSpace(imagePath))
                LoadImageToPictureBox(imagePath);
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            if (currentAnimal == null)
                return;

          
            currentAnimal.Status = Status.Adopted;
            status.Text = currentAnimal.Status.ToString();
            button1.Enabled = false;

            MessageBox.Show($"{currentAnimal.Name} has been adopted.", "Adopted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void picture_Click(object sender, EventArgs e)
        {

        }

        
        private void LoadImageToPictureBox(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path) || pictureBox1 == null)
                    return;

             
                var prev = pictureBox1.Image;
                if (prev != null)
                {
                    pictureBox1.Image = null;
                    prev.Dispose();
                }

                using var fs = File.OpenRead(path);
                using var temp = Image.FromStream(fs);
                pictureBox1.Image = new Bitmap(temp);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch
            {
              
            }
        }

        
        private string? FindImagePathForName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".bmp" };
            var baseDirs = new[]
            {
                AppDomain.CurrentDomain.BaseDirectory,
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory ?? string.Empty, "Images")
            }.Where(Directory.Exists).Distinct().ToArray();

            // try exact name matches first
            foreach (var dir in baseDirs)
            {
                foreach (var ext in allowedExts)
                {
                    var candidate = Path.Combine(dir, name + ext);
                    if (File.Exists(candidate))
                        return candidate;
                }
            }

            
            foreach (var dir in baseDirs)
            {
                try
                {
                    var files = Directory.EnumerateFiles(dir)
                        .Where(f => allowedExts.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase));

                    foreach (var f in files)
                    {
                        var fileNameNoExt = Path.GetFileNameWithoutExtension(f);
                        if (string.Equals(fileNameNoExt, name, StringComparison.OrdinalIgnoreCase)
                            || fileNameNoExt.StartsWith(name + "_", StringComparison.OrdinalIgnoreCase)
                            || fileNameNoExt.StartsWith(name + " ", StringComparison.OrdinalIgnoreCase))
                        {
                            return f;
                        }
                    }
                }
                catch
                {
                
                }
            }

            return null;
        }
    }
}

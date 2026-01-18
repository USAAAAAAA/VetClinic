using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace VetClinic
{
    public partial class New_Pet : Form
    {
        private readonly Action<IAnimal>? onAdd;
        private string? imageFullPath;

        
        private readonly System.Collections.Generic.Dictionary<Control, Label> errorLabels = new();

        public New_Pet()
        {
            InitializeComponent();
        }

        
        public New_Pet(Action<IAnimal> onAdd) : this()
        {
            this.onAdd = onAdd ?? throw new ArgumentNullException(nameof(onAdd));
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void New_Pet_Load(object sender, EventArgs e)
        {

            radioButton1.CheckedChanged -= RadioButtons_CheckedChanged;
            radioButton2.CheckedChanged -= RadioButtons_CheckedChanged;

            radioButton1.CheckedChanged += RadioButtons_CheckedChanged;
            radioButton2.CheckedChanged += RadioButtons_CheckedChanged;

          
            textBox5.Click -= TextBoxImage_Click;
            textBox5.Click += TextBoxImage_Click;

            
            EnsureErrorLabel(textBox1);
            EnsureErrorLabel(textBox2);
            EnsureErrorLabel(textBox3);
            EnsureErrorLabel(richTextBox1);
            EnsureErrorLabel(textBox4);
            EnsureErrorLabel(textBox5);
            EnsureErrorLabel(textBox6);

         
            UpdateFavoriteToyVisibility();

            if (!string.IsNullOrWhiteSpace(imageFullPath))
                LoadImageToPictureBox(imageFullPath);
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            
            if (!CheckIfInputsAreValid())
                return;

           
            var created = CreateNewAnimal();
            if (created == null)
            {
                MessageBox.Show("Failed to create animal. Please check inputs.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            created.Status = Status.NotAdopted;

            
            onAdd?.Invoke(created);

            
            if (!string.IsNullOrWhiteSpace(imageFullPath))
                LoadImageToPictureBox(imageFullPath);

            
            this.DialogResult = DialogResult.OK;
            MessageBox.Show($"{created.Name} added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        
        private bool CheckIfInputsAreValid()
        {
          
            HideAllErrorLabels();

            var hasError = false;

           
            if (!CheckIfValid(textBox1, 3))
                hasError = true;

            
            if (!CheckIfValid(textBox2, 5))
                hasError = true;

           
            if (!CheckIfValid(textBox4, 3))
                hasError = true;

            if (!CheckIfValid(richTextBox1, 10))
                hasError = true;

            
            if (!CheckIfValidDouble(textBox3, 0.5))
                hasError = true;

           
            if (!CheckIfNotEmpty(imageFullPath, textBox5))
                hasError = true;

           
            if (radioButton2.Checked)
            {
                if (!CheckIfValid(textBox6, 3))
                    hasError = true;
            }
            else
            {
                
                HideValidationErrorForControl(textBox6);
            }

            return !hasError;
        }

     
        private bool CheckIfValid(TextBoxBase textControl, int minLength)
        {
            var text = textControl.Text?.Trim() ?? string.Empty;
            if (text.Length < minLength)
            {
                var msg = textControl is RichTextBox
                    ? $"Medical history must be at least {minLength} characters."
                    : $"Enter at least {minLength} characters.";

                ShowValidationErrorForControl(textControl, msg);
                return false;
            }

            HideValidationErrorForControl(textControl);
            return true;
        }

        
        private bool CheckIfValidDouble(TextBox textBox, double min)
        {
            var raw = textBox.Text?.Trim() ?? string.Empty;
            if (!double.TryParse(raw, out var value))
            {
                ShowValidationErrorForControl(textBox, "Enter a valid number for weight.");
                return false;
            }

            if (value < min)
            {
                ShowValidationErrorForControl(textBox, $"Weight must be at least {min}.");
                return false;
            }

            HideValidationErrorForControl(textBox);
            return true;
        }

      
        private bool CheckIfNotEmpty(string? value, Control controlForError)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                ShowValidationErrorForControl(controlForError, "Please select an image file.");
                return false;
            }

            HideValidationErrorForControl(controlForError);
            return true;
        }

       
        private IAnimal? CreateNewAnimal()
        {
            var name = textBox1.Text.Trim();
            var birthday = dateTimePicker1.Value;
            var breed = textBox2.Text.Trim();
            var medicalHistory = richTextBox1.Text.Trim();
            var color = textBox4.Text.Trim();
            var weight = double.Parse(textBox3.Text.Trim());
            var imagePathToStore = imageFullPath ?? string.Empty;

            IAnimal? created = null;

            if (radioButton1.Checked) // Dog
            {
                
                var dog = new Dog(name, birthday, medicalHistory, breed, weight, color)
                {
                    Image = imagePathToStore
                };
                created = dog;
            }
            else if (radioButton2.Checked)
            {
               
                var favToy = textBox6.Text.Trim();
                var cat = CreateCat(name, birthday, breed, medicalHistory, weight, color, favToy);
                cat.Image = imagePathToStore;
                created = cat;
            }

            return created;
        }

        
        private Cat CreateCat(string name, DateTime birthday, string breed, string medicalHistory, double weight, string color, string favouriteToy)
        {
            var cat = new Cat(name, birthday, breed, medicalHistory, weight, color, favouriteToy)
            {
                Status = Status.NotAdopted
            };
            return cat;
        }

        
        private void EnsureErrorLabel(Control control)
        {
            if (control == null)
                return;

            if (errorLabels.ContainsKey(control))
                return;

            var parent = control.Parent ?? this;
            var lbl = new Label
            {
                ForeColor = Color.Red,
                AutoSize = true,
                Visible = false,
                Font = new Font(this.Font.FontFamily, 8f),
                Left = control.Left,
                Top = control.Bottom + 3,
                
                Anchor = (control.Anchor)
            };

          
            parent.Controls.Add(lbl);
            
            lbl.BringToFront();
            errorLabels[control] = lbl;
        }


        private void ShowValidationErrorForControl(Control control, string message)
        {
            if (control == null)
            {
                MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!errorLabels.ContainsKey(control))
                EnsureErrorLabel(control);

            var lbl = errorLabels[control];
            lbl.Text = message;
            lbl.Visible = true;
        }

      
        private void HideValidationErrorForControl(Control control)
        {
            if (control == null)
                return;

            if (errorLabels.TryGetValue(control, out var lbl))
                lbl.Visible = false;
        }

       
        private void HideAllErrorLabels()
        {
            foreach (var kv in errorLabels)
                kv.Value.Visible = false;
        }

        
        private void RadioButtons_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateFavoriteToyVisibility();
        }

        private void UpdateFavoriteToyVisibility()
        {
            var isCat = radioButton2.Checked;

       
            textBox6.Visible = isCat;

            if (this.Controls.Contains(label9))
                label9.Visible = isCat;

          
            if (errorLabels.TryGetValue(textBox6, out var lbl))
                lbl.Visible = isCat && lbl.Visible;
        }

        
        private void TextBoxImage_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Select an image",
                CheckFileExists = true,
                Multiselect = false
            };

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                imageFullPath = dlg.FileName;
                textBox5.Text = Path.GetFileName(imageFullPath);
                HideValidationErrorForControl(textBox5);

                
                if (!string.IsNullOrWhiteSpace(imageFullPath))
                    LoadImageToPictureBox(imageFullPath);
            }
        }

     
        private void LoadImageToPictureBox(string path)
        {
            try
            {
                if (!File.Exists(path) || pictureBox1 == null)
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
                ShowValidationErrorForControl(textBox5, "Unable to load image.");
            }
        }

        
        private Label? FindAssociatedLabel(Control control)
        {
            Control? found = null;
            var allLabels = this.GetAllControls().OfType<Label>().ToList();
            var candidates = allLabels
                .Where(l => l.Visible && (l.Right <= control.Left + 10) && Math.Abs(l.Top - control.Top) <= 12)
                .OrderByDescending(l => l.Right)
                .ToList();

            if (candidates.Any())
                return candidates.First();

            var keyword = allLabels.FirstOrDefault(l => l.Text != null && (l.Text.ToLower().Contains("toy") || l.Text.ToLower().Contains("favo") || l.Text.ToLower().Contains("favour")));
            if (keyword != null)
                return keyword;

            return null;
        }

       
        private System.Collections.Generic.IEnumerable<Control> GetAllControls()
        {
            var stack = new System.Collections.Generic.Stack<Control>();
            stack.Push(this);
            while (stack.Count > 0)
            {
                var c = stack.Pop();
                foreach (Control child in c.Controls)
                {
                    yield return child;
                    stack.Push(child);
                }
            }
        }
    }
}

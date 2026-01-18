namespace VetClinic
{
    partial class PetDetailsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            type = new TextBox();
            label2 = new Label();
            birthday = new DateTimePicker();
            label3 = new Label();
            breed = new TextBox();
            label4 = new Label();
            medicalH = new RichTextBox();
            label5 = new Label();
            weight = new TextBox();
            label6 = new Label();
            color = new TextBox();
            label7 = new Label();
            favouriteToy = new TextBox();
            label8 = new Label();
            status = new TextBox();
            name = new Label();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(156, 116);
            label1.Name = "label1";
            label1.Size = new Size(40, 20);
            label1.TabIndex = 0;
            label1.Text = "Type";
            // 
            // type
            // 
            type.Location = new Point(219, 117);
            type.Name = "type";
            type.Size = new Size(125, 27);
            type.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(132, 171);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 2;
            label2.Text = "Birthday";
            // 
            // birthday
            // 
            birthday.Location = new Point(219, 171);
            birthday.Name = "birthday";
            birthday.Size = new Size(250, 27);
            birthday.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(147, 232);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 4;
            label3.Text = "Breed";
            // 
            // breed
            // 
            breed.Location = new Point(219, 232);
            breed.Name = "breed";
            breed.Size = new Size(125, 27);
            breed.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(132, 286);
            label4.Name = "label4";
            label4.Size = new Size(109, 20);
            label4.TabIndex = 6;
            label4.Text = "MedicalHistory";
            // 
            // medicalH
            // 
            medicalH.Location = new Point(247, 286);
            medicalH.Name = "medicalH";
            medicalH.Size = new Size(178, 51);
            medicalH.TabIndex = 7;
            medicalH.Text = "";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(512, 100);
            label5.Name = "label5";
            label5.Size = new Size(56, 20);
            label5.TabIndex = 8;
            label5.Text = "Weight";
            // 
            // weight
            // 
            weight.Location = new Point(597, 100);
            weight.Name = "weight";
            weight.Size = new Size(125, 27);
            weight.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(512, 145);
            label6.Name = "label6";
            label6.Size = new Size(45, 20);
            label6.TabIndex = 10;
            label6.Text = "Color";
            // 
            // color
            // 
            color.Location = new Point(597, 142);
            color.Name = "color";
            color.Size = new Size(125, 27);
            color.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(486, 192);
            label7.Name = "label7";
            label7.Size = new Size(92, 20);
            label7.TabIndex = 12;
            label7.Text = "FavouriteToy";
            // 
            // favouriteToy
            // 
            favouriteToy.Location = new Point(597, 192);
            favouriteToy.Name = "favouriteToy";
            favouriteToy.Size = new Size(125, 27);
            favouriteToy.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(486, 250);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 14;
            label8.Text = "Status";
            // 
            // status
            // 
            status.Location = new Point(597, 247);
            status.Name = "status";
            status.Size = new Size(125, 27);
            status.TabIndex = 15;
            // 
            // name
            // 
            name.AutoSize = true;
            name.Font = new Font("Segoe UI", 25F);
            name.Location = new Point(333, 24);
            name.Name = "name";
            name.Size = new Size(136, 57);
            name.TabIndex = 16;
            name.Text = "label9";
            // 
            // button1
            // 
            button1.Location = new Point(541, 317);
            button1.Name = "button1";
            button1.Size = new Size(123, 46);
            button1.TabIndex = 17;
            button1.Text = "Adopt";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(24, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 62);
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            // 
            // PetDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lime;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(name);
            Controls.Add(status);
            Controls.Add(label8);
            Controls.Add(favouriteToy);
            Controls.Add(label7);
            Controls.Add(color);
            Controls.Add(label6);
            Controls.Add(weight);
            Controls.Add(label5);
            Controls.Add(medicalH);
            Controls.Add(label4);
            Controls.Add(breed);
            Controls.Add(label3);
            Controls.Add(birthday);
            Controls.Add(label2);
            Controls.Add(type);
            Controls.Add(label1);
            Name = "PetDetailsForm";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox type;
        private Label label2;
        private DateTimePicker birthday;
        private Label label3;
        private TextBox breed;
        private Label label4;
        private RichTextBox medicalH;
        private Label label5;
        private TextBox weight;
        private Label label6;
        private TextBox color;
        private Label label7;
        private TextBox favouriteToy;
        private Label label8;
        private TextBox status;
        private Label name;
        private Button button1;
        private PictureBox pictureBox1;
    }
}
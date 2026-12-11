namespace Tyuiu.VazhnikLN.Sprint6.Task0.V6
{
    partial class ForrmAbout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ForrmAbout));
            SpravkaTextBox = new TextBox();
            DescriptionTextBox = new TextBox();
            BackButton = new Button();
            SuspendLayout();
            // 
            // SpravkaTextBox
            // 
            SpravkaTextBox.BackColor = Color.FromArgb(64, 64, 64);
            SpravkaTextBox.BorderStyle = BorderStyle.None;
            SpravkaTextBox.Font = new Font("Segoe UI Black", 20.25F, FontStyle.Bold);
            SpravkaTextBox.ForeColor = Color.White;
            SpravkaTextBox.Location = new Point(29, 30);
            SpravkaTextBox.Name = "SpravkaTextBox";
            SpravkaTextBox.ReadOnly = true;
            SpravkaTextBox.Size = new Size(816, 37);
            SpravkaTextBox.TabIndex = 0;
            SpravkaTextBox.Text = "Справка";
            // 
            // DescriptionTextBox
            // 
            DescriptionTextBox.BackColor = Color.FromArgb(64, 64, 64);
            DescriptionTextBox.BorderStyle = BorderStyle.None;
            DescriptionTextBox.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DescriptionTextBox.ForeColor = Color.White;
            DescriptionTextBox.Location = new Point(29, 88);
            DescriptionTextBox.Multiline = true;
            DescriptionTextBox.Name = "DescriptionTextBox";
            DescriptionTextBox.ReadOnly = true;
            DescriptionTextBox.Size = new Size(585, 256);
            DescriptionTextBox.TabIndex = 1;
            DescriptionTextBox.Text = resources.GetString("DescriptionTextBox.Text");
            // 
            // BackButton
            // 
            BackButton.BackgroundImage = Properties.Resources.BackButtonImage;
            BackButton.FlatStyle = FlatStyle.Flat;
            BackButton.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            BackButton.ForeColor = Color.FromArgb(64, 64, 64);
            BackButton.Location = new Point(718, 368);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(70, 70);
            BackButton.TabIndex = 2;
            BackButton.UseVisualStyleBackColor = true;
            BackButton.Click += BackButton_Click;
            // 
            // ForrmAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(800, 450);
            Controls.Add(BackButton);
            Controls.Add(DescriptionTextBox);
            Controls.Add(SpravkaTextBox);
            MaximumSize = new Size(816, 489);
            MinimumSize = new Size(816, 489);
            Name = "ForrmAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ForrmAbout";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox SpravkaTextBox;
        private TextBox DescriptionTextBox;
        private Button BackButton;
    }
}
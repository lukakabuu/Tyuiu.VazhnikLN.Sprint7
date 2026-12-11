namespace Tyuiu.VazhnikLN.Sprint6.Task0.V6
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            PanelTop = new Panel();
            SaveNewPacientButton = new Button();
            AddPacientButton = new Button();
            DataChangesButton = new Button();
            SaveChangesButton = new Button();
            HelpButton = new Button();
            PanelRight = new Panel();
            GroupBoxRightPanel = new GroupBox();
            dataGridViewTask = new DataGridView();
            SaveTextButton = new Button();
            DataPacientTextBox_ReadOnly = new TextBox();
            PanelLeft = new Panel();
            GroupBoxLeft = new GroupBox();
            NoteTextBox = new TextBox();
            SearchPacientButton = new Button();
            FIOWrite_TextBox_ReadOnly = new TextBox();
            DateBirthTextBoxWrite = new TextBox();
            EnterDateOfBirth_TextBox_ReadOnly = new TextBox();
            FIOTextBoxWrite = new TextBox();
            splitter1 = new Splitter();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            toolTipTask = new ToolTip(components);
            backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            saveFileDialogTask = new SaveFileDialog();
            PanelTop.SuspendLayout();
            PanelRight.SuspendLayout();
            GroupBoxRightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask).BeginInit();
            PanelLeft.SuspendLayout();
            GroupBoxLeft.SuspendLayout();
            SuspendLayout();
            // 
            // PanelTop
            // 
            PanelTop.BackColor = Color.FromArgb(64, 64, 64);
            PanelTop.Controls.Add(SaveNewPacientButton);
            PanelTop.Controls.Add(AddPacientButton);
            PanelTop.Controls.Add(DataChangesButton);
            PanelTop.Controls.Add(SaveChangesButton);
            PanelTop.Controls.Add(HelpButton);
            PanelTop.Dock = DockStyle.Top;
            PanelTop.Location = new Point(0, 0);
            PanelTop.Name = "PanelTop";
            PanelTop.Size = new Size(798, 133);
            PanelTop.TabIndex = 0;
            // 
            // SaveNewPacientButton
            // 
            SaveNewPacientButton.Location = new Point(334, 38);
            SaveNewPacientButton.Name = "SaveNewPacientButton";
            SaveNewPacientButton.Size = new Size(82, 69);
            SaveNewPacientButton.TabIndex = 3;
            SaveNewPacientButton.Text = "Сохранить";
            toolTipTask.SetToolTip(SaveNewPacientButton, "Сохранить данные о новом пациенте");
            SaveNewPacientButton.UseVisualStyleBackColor = true;
            SaveNewPacientButton.Visible = false;
            SaveNewPacientButton.Click += SaveNewPacientButton_Click;
            // 
            // AddPacientButton
            // 
            AddPacientButton.BackgroundImage = (Image)resources.GetObject("AddPacientButton.BackgroundImage");
            AddPacientButton.FlatStyle = FlatStyle.Flat;
            AddPacientButton.ForeColor = Color.FromArgb(64, 64, 64);
            AddPacientButton.Location = new Point(234, 37);
            AddPacientButton.Name = "AddPacientButton";
            AddPacientButton.Size = new Size(70, 70);
            AddPacientButton.TabIndex = 9;
            toolTipTask.SetToolTip(AddPacientButton, "Изменить данные о пациенте:");
            AddPacientButton.UseVisualStyleBackColor = true;
            AddPacientButton.Click += AddPacientButton_Click;
            // 
            // DataChangesButton
            // 
            DataChangesButton.BackgroundImage = Properties.Resources.DataChangesButtonImage;
            DataChangesButton.FlatStyle = FlatStyle.Flat;
            DataChangesButton.ForeColor = Color.FromArgb(64, 64, 64);
            DataChangesButton.Location = new Point(37, 38);
            DataChangesButton.Name = "DataChangesButton";
            DataChangesButton.Size = new Size(70, 70);
            DataChangesButton.TabIndex = 8;
            toolTipTask.SetToolTip(DataChangesButton, "Изменить данные о пациенте:");
            DataChangesButton.UseVisualStyleBackColor = true;
            DataChangesButton.Click += DataChangesButton_Click;
            // 
            // SaveChangesButton
            // 
            SaveChangesButton.BackgroundImage = Properties.Resources.SaveButtonImage;
            SaveChangesButton.Enabled = false;
            SaveChangesButton.FlatStyle = FlatStyle.Flat;
            SaveChangesButton.Location = new Point(137, 37);
            SaveChangesButton.Name = "SaveChangesButton";
            SaveChangesButton.Size = new Size(70, 70);
            SaveChangesButton.TabIndex = 2;
            toolTipTask.SetToolTip(SaveChangesButton, "Сохранить изменения о данных пациента или сохранить данные о новом пациенте\r\n");
            SaveChangesButton.UseVisualStyleBackColor = true;
            SaveChangesButton.Click += SaveChangesButton_Click;
            // 
            // HelpButton
            // 
            HelpButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            HelpButton.BackgroundImage = Properties.Resources.HelpButtonImage;
            HelpButton.FlatStyle = FlatStyle.Flat;
            HelpButton.ForeColor = Color.FromArgb(64, 64, 64);
            HelpButton.Location = new Point(705, 38);
            HelpButton.Name = "HelpButton";
            HelpButton.Size = new Size(71, 69);
            HelpButton.TabIndex = 7;
            toolTipTask.SetToolTip(HelpButton, "Справка");
            HelpButton.UseVisualStyleBackColor = true;
            HelpButton.Click += HelpButton_Click;
            // 
            // PanelRight
            // 
            PanelRight.BackColor = Color.FromArgb(64, 64, 64);
            PanelRight.Controls.Add(GroupBoxRightPanel);
            PanelRight.Dock = DockStyle.Fill;
            PanelRight.Location = new Point(396, 133);
            PanelRight.Name = "PanelRight";
            PanelRight.Size = new Size(402, 278);
            PanelRight.TabIndex = 0;
            // 
            // GroupBoxRightPanel
            // 
            GroupBoxRightPanel.Controls.Add(dataGridViewTask);
            GroupBoxRightPanel.Controls.Add(SaveTextButton);
            GroupBoxRightPanel.Controls.Add(DataPacientTextBox_ReadOnly);
            GroupBoxRightPanel.Dock = DockStyle.Fill;
            GroupBoxRightPanel.Location = new Point(0, 0);
            GroupBoxRightPanel.Name = "GroupBoxRightPanel";
            GroupBoxRightPanel.Padding = new Padding(10);
            GroupBoxRightPanel.Size = new Size(402, 278);
            GroupBoxRightPanel.TabIndex = 8;
            GroupBoxRightPanel.TabStop = false;
            // 
            // dataGridViewTask
            // 
            dataGridViewTask.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewTask.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTask.Location = new Point(13, 64);
            dataGridViewTask.Name = "dataGridViewTask";
            dataGridViewTask.ReadOnly = true;
            dataGridViewTask.Size = new Size(376, 146);
            dataGridViewTask.TabIndex = 3;
            // 
            // SaveTextButton
            // 
            SaveTextButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            SaveTextButton.BackgroundImage = Properties.Resources.SaveTextButtonImage__1_;
            SaveTextButton.FlatStyle = FlatStyle.Flat;
            SaveTextButton.ForeColor = Color.FromArgb(64, 64, 64);
            SaveTextButton.Location = new Point(339, 216);
            SaveTextButton.Name = "SaveTextButton";
            SaveTextButton.Size = new Size(51, 50);
            SaveTextButton.TabIndex = 2;
            toolTipTask.SetToolTip(SaveTextButton, "Сохранить данные о пациенте в окне");
            SaveTextButton.UseVisualStyleBackColor = true;
            SaveTextButton.Click += SaveTextButton_Click;
            // 
            // DataPacientTextBox_ReadOnly
            // 
            DataPacientTextBox_ReadOnly.BackColor = Color.FromArgb(64, 64, 64);
            DataPacientTextBox_ReadOnly.BorderStyle = BorderStyle.None;
            DataPacientTextBox_ReadOnly.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DataPacientTextBox_ReadOnly.ForeColor = Color.White;
            DataPacientTextBox_ReadOnly.Location = new Point(13, 32);
            DataPacientTextBox_ReadOnly.Name = "DataPacientTextBox_ReadOnly";
            DataPacientTextBox_ReadOnly.ReadOnly = true;
            DataPacientTextBox_ReadOnly.Size = new Size(218, 26);
            DataPacientTextBox_ReadOnly.TabIndex = 0;
            DataPacientTextBox_ReadOnly.Text = "Данные о пациенте:";
            // 
            // PanelLeft
            // 
            PanelLeft.BackColor = Color.FromArgb(64, 64, 64);
            PanelLeft.Controls.Add(GroupBoxLeft);
            PanelLeft.Dock = DockStyle.Left;
            PanelLeft.Location = new Point(0, 133);
            PanelLeft.Name = "PanelLeft";
            PanelLeft.Size = new Size(393, 278);
            PanelLeft.TabIndex = 0;
            // 
            // GroupBoxLeft
            // 
            GroupBoxLeft.Controls.Add(NoteTextBox);
            GroupBoxLeft.Controls.Add(SearchPacientButton);
            GroupBoxLeft.Controls.Add(FIOWrite_TextBox_ReadOnly);
            GroupBoxLeft.Controls.Add(DateBirthTextBoxWrite);
            GroupBoxLeft.Controls.Add(EnterDateOfBirth_TextBox_ReadOnly);
            GroupBoxLeft.Controls.Add(FIOTextBoxWrite);
            GroupBoxLeft.Dock = DockStyle.Fill;
            GroupBoxLeft.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            GroupBoxLeft.ForeColor = Color.White;
            GroupBoxLeft.Location = new Point(0, 0);
            GroupBoxLeft.Name = "GroupBoxLeft";
            GroupBoxLeft.Padding = new Padding(10);
            GroupBoxLeft.Size = new Size(393, 278);
            GroupBoxLeft.TabIndex = 0;
            GroupBoxLeft.TabStop = false;
            // 
            // NoteTextBox
            // 
            NoteTextBox.BackColor = Color.FromArgb(64, 64, 64);
            NoteTextBox.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            NoteTextBox.ForeColor = Color.White;
            NoteTextBox.Location = new Point(12, 176);
            NoteTextBox.Multiline = true;
            NoteTextBox.Name = "NoteTextBox";
            NoteTextBox.ReadOnly = true;
            NoteTextBox.Size = new Size(282, 85);
            NoteTextBox.TabIndex = 7;
            NoteTextBox.Text = "Примечание: ФИO вводить через пробел. Дату рождения через точки\r\nПример: Петров Иван Алексеевич, 21.12.2008\r\n";
            // 
            // SearchPacientButton
            // 
            SearchPacientButton.BackColor = Color.FromArgb(64, 64, 64);
            SearchPacientButton.BackgroundImage = (Image)resources.GetObject("SearchPacientButton.BackgroundImage");
            SearchPacientButton.FlatStyle = FlatStyle.Flat;
            SearchPacientButton.ForeColor = Color.FromArgb(64, 64, 64);
            SearchPacientButton.Image = Properties.Resources.SearchButton;
            SearchPacientButton.Location = new Point(312, 200);
            SearchPacientButton.Name = "SearchPacientButton";
            SearchPacientButton.Size = new Size(63, 61);
            SearchPacientButton.TabIndex = 6;
            toolTipTask.SetToolTip(SearchPacientButton, "Найти пациента\r\n");
            SearchPacientButton.UseVisualStyleBackColor = false;
            SearchPacientButton.Click += SearchPacientButton_Click;
            // 
            // FIOWrite_TextBox_ReadOnly
            // 
            FIOWrite_TextBox_ReadOnly.BackColor = Color.FromArgb(64, 64, 64);
            FIOWrite_TextBox_ReadOnly.BorderStyle = BorderStyle.None;
            FIOWrite_TextBox_ReadOnly.ForeColor = Color.White;
            FIOWrite_TextBox_ReadOnly.Location = new Point(13, 32);
            FIOWrite_TextBox_ReadOnly.Name = "FIOWrite_TextBox_ReadOnly";
            FIOWrite_TextBox_ReadOnly.ReadOnly = true;
            FIOWrite_TextBox_ReadOnly.Size = new Size(343, 26);
            FIOWrite_TextBox_ReadOnly.TabIndex = 3;
            FIOWrite_TextBox_ReadOnly.Text = "Введите ФИО пациента\r\n:";
            // 
            // DateBirthTextBoxWrite
            // 
            DateBirthTextBoxWrite.BackColor = Color.Gray;
            DateBirthTextBoxWrite.BorderStyle = BorderStyle.FixedSingle;
            DateBirthTextBoxWrite.ForeColor = Color.White;
            DateBirthTextBoxWrite.Location = new Point(12, 135);
            DateBirthTextBoxWrite.Name = "DateBirthTextBoxWrite";
            DateBirthTextBoxWrite.Size = new Size(368, 33);
            DateBirthTextBoxWrite.TabIndex = 2;
            // 
            // EnterDateOfBirth_TextBox_ReadOnly
            // 
            EnterDateOfBirth_TextBox_ReadOnly.BackColor = Color.FromArgb(64, 64, 64);
            EnterDateOfBirth_TextBox_ReadOnly.BorderStyle = BorderStyle.None;
            EnterDateOfBirth_TextBox_ReadOnly.ForeColor = Color.White;
            EnterDateOfBirth_TextBox_ReadOnly.Location = new Point(13, 103);
            EnterDateOfBirth_TextBox_ReadOnly.Name = "EnterDateOfBirth_TextBox_ReadOnly";
            EnterDateOfBirth_TextBox_ReadOnly.ReadOnly = true;
            EnterDateOfBirth_TextBox_ReadOnly.Size = new Size(343, 26);
            EnterDateOfBirth_TextBox_ReadOnly.TabIndex = 1;
            EnterDateOfBirth_TextBox_ReadOnly.Text = "Введите дату рождения пациента:";
            // 
            // FIOTextBoxWrite
            // 
            FIOTextBoxWrite.BackColor = Color.Gray;
            FIOTextBoxWrite.BorderStyle = BorderStyle.FixedSingle;
            FIOTextBoxWrite.ForeColor = Color.White;
            FIOTextBoxWrite.Location = new Point(12, 64);
            FIOTextBoxWrite.Name = "FIOTextBoxWrite";
            FIOTextBoxWrite.Size = new Size(368, 33);
            FIOTextBoxWrite.TabIndex = 0;
            // 
            // splitter1
            // 
            splitter1.BackColor = Color.FromArgb(64, 64, 64);
            splitter1.Location = new Point(393, 133);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(3, 278);
            splitter1.TabIndex = 1;
            splitter1.TabStop = false;
            // 
            // toolTipTask
            // 
            toolTipTask.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(798, 411);
            Controls.Add(PanelRight);
            Controls.Add(splitter1);
            Controls.Add(PanelLeft);
            Controls.Add(PanelTop);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(800, 450);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Поликлиника";
            PanelTop.ResumeLayout(false);
            PanelRight.ResumeLayout(false);
            GroupBoxRightPanel.ResumeLayout(false);
            GroupBoxRightPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask).EndInit();
            PanelLeft.ResumeLayout(false);
            GroupBoxLeft.ResumeLayout(false);
            GroupBoxLeft.PerformLayout();
            ResumeLayout(false);
        }


        #endregion

        private Panel PanelTop;
        private Panel PanelRight;
        private Panel PanelLeft;
        private Splitter splitter1;
        private GroupBox GroupBoxLeft;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TextBox FIOTextBoxWrite;
        private ToolTip toolTipTask;
        private TextBox EnterDateOfBirth_TextBox_ReadOnly;
        private TextBox DateBirthTextBoxWrite;
        private TextBox FIOWrite_TextBox_ReadOnly;
        private Button SearchPacientButton;
        private Button HelpButton;
        private GroupBox GroupBoxRightPanel;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private TextBox DataPacientTextBox_ReadOnly;
        private Button SaveChangesButton;
        private Button DataChangesButton;
        private TextBox NoteTextBox;
        private SaveFileDialog saveFileDialogTask;
        private Button AddPacientButton;
        private Button SaveTextButton;
        private Button SaveNewPacientButton;
        private DataGridView dataGridViewTask;
    }
}

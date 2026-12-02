namespace MVCConsoleApp.WindowsForm
{
    partial class FormPersonEdit
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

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
            labelRole = new Label();
            comboBoxRole = new ComboBox();
            labelFullName = new Label();
            textBoxFullName = new TextBox();
            labelEmail = new Label();
            textBoxEmail = new TextBox();
            labelPhone = new Label();
            textBoxPhone = new TextBox();
            panelPerformer = new Panel();
            panelCrew = new Panel();
            panelVendor = new Panel();
            labelFee = new Label();
            textBoxFee = new TextBox();
            labelGenres = new Label();
            textBoxGenres = new TextBox();
            labelGenresHint = new Label();
            labelHourlyRate = new Label();
            textBoxHourlyRate = new TextBox();
            labelEmploymentType = new Label();
            comboBoxEmploymentType = new ComboBox();
            labelWeeklyHours = new Label();
            textBoxWeeklyHours = new TextBox();
            labelHoursHint = new Label();
            labelStallName = new Label();
            textBoxStallName = new TextBox();
            labelCategories = new Label();
            textBoxCategories = new TextBox();
            labelCategoriesHint = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            panelPerformer.SuspendLayout();
            panelCrew.SuspendLayout();
            panelVendor.SuspendLayout();
            SuspendLayout();
            // 
            // labelRole
            // 
            labelRole.AutoSize = true;
            labelRole.Location = new Point(20, 22);
            labelRole.Name = "labelRole";
            labelRole.Size = new Size(100, 15);
            labelRole.Text = "Role";
            labelRole.TabIndex = 0;
            // 
            // comboBoxRole
            // 
            comboBoxRole.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRole.FormattingEnabled = true;
            comboBoxRole.Location = new Point(140, 19);
            comboBoxRole.Name = "comboBoxRole";
            comboBoxRole.Size = new Size(280, 23);
            comboBoxRole.TabIndex = 1;
            comboBoxRole.SelectedIndexChanged += comboBoxRole_SelectedIndexChanged;
            // 
            // labelFullName
            // 
            labelFullName.AutoSize = true;
            labelFullName.Location = new Point(20, 62);
            labelFullName.Name = "labelFullName";
            labelFullName.Size = new Size(100, 15);
            labelFullName.Text = "Full name";
            labelFullName.TabIndex = 2;
            // 
            // textBoxFullName
            // 
            textBoxFullName.Location = new Point(140, 59);
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(280, 23);
            textBoxFullName.TabIndex = 3;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(20, 102);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(100, 15);
            labelEmail.Text = "Email";
            labelEmail.TabIndex = 4;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(140, 99);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(280, 23);
            textBoxEmail.TabIndex = 5;
            // 
            // labelPhone
            // 
            labelPhone.AutoSize = true;
            labelPhone.Location = new Point(20, 142);
            labelPhone.Name = "labelPhone";
            labelPhone.Size = new Size(100, 15);
            labelPhone.Text = "Telephone";
            labelPhone.TabIndex = 6;
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(140, 139);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(280, 23);
            textBoxPhone.TabIndex = 7;
            // 
            // panelPerformer
            // 
            panelPerformer.Location = new Point(20, 185);
            panelPerformer.Name = "panelPerformer";
            panelPerformer.Size = new Size(420, 130);
            // 
            // panelCrew
            // 
            panelCrew.Location = new Point(20, 185);
            panelCrew.Name = "panelCrew";
            panelCrew.Size = new Size(420, 130);
            // 
            // panelVendor
            // 
            panelVendor.Location = new Point(20, 185);
            panelVendor.Name = "panelVendor";
            panelVendor.Size = new Size(420, 130);
            // 
            // labelFee
            // 
            labelFee.AutoSize = true;
            labelFee.Location = new Point(0, 8);
            labelFee.Name = "labelFee";
            labelFee.Size = new Size(100, 15);
            labelFee.Text = "Fee";
            labelFee.TabIndex = 11;
            // 
            // textBoxFee
            // 
            textBoxFee.Location = new Point(120, 5);
            textBoxFee.Name = "textBoxFee";
            textBoxFee.Size = new Size(200, 23);
            textBoxFee.TabIndex = 12;
            // 
            // labelGenres
            // 
            labelGenres.AutoSize = true;
            labelGenres.Location = new Point(0, 48);
            labelGenres.Name = "labelGenres";
            labelGenres.Size = new Size(100, 15);
            labelGenres.Text = "Genres";
            labelGenres.TabIndex = 13;
            // 
            // textBoxGenres
            // 
            textBoxGenres.Location = new Point(120, 45);
            textBoxGenres.Name = "textBoxGenres";
            textBoxGenres.Size = new Size(280, 23);
            textBoxGenres.TabIndex = 14;
            // 
            // labelGenresHint
            // 
            labelGenresHint.AutoSize = true;
            labelGenresHint.ForeColor = SystemColors.GrayText;
            labelGenresHint.Location = new Point(120, 72);
            labelGenresHint.Name = "labelGenresHint";
            labelGenresHint.Size = new Size(200, 15);
            labelGenresHint.Text = "Separate genres with commas, e.g. Rock, Pop";
            labelGenresHint.TabIndex = 15;
            // 
            // labelHourlyRate
            // 
            labelHourlyRate.AutoSize = true;
            labelHourlyRate.Location = new Point(0, 8);
            labelHourlyRate.Name = "labelHourlyRate";
            labelHourlyRate.Size = new Size(100, 15);
            labelHourlyRate.Text = "Hourly rate";
            labelHourlyRate.TabIndex = 16;
            // 
            // textBoxHourlyRate
            // 
            textBoxHourlyRate.Location = new Point(120, 5);
            textBoxHourlyRate.Name = "textBoxHourlyRate";
            textBoxHourlyRate.Size = new Size(200, 23);
            textBoxHourlyRate.TabIndex = 17;
            // 
            // labelEmploymentType
            // 
            labelEmploymentType.AutoSize = true;
            labelEmploymentType.Location = new Point(0, 48);
            labelEmploymentType.Name = "labelEmploymentType";
            labelEmploymentType.Size = new Size(100, 15);
            labelEmploymentType.Text = "Employment type";
            labelEmploymentType.TabIndex = 18;
            // 
            // comboBoxEmploymentType
            // 
            comboBoxEmploymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEmploymentType.FormattingEnabled = true;
            comboBoxEmploymentType.Location = new Point(120, 45);
            comboBoxEmploymentType.Name = "comboBoxEmploymentType";
            comboBoxEmploymentType.Size = new Size(200, 23);
            comboBoxEmploymentType.TabIndex = 19;
            // 
            // labelWeeklyHours
            // 
            labelWeeklyHours.AutoSize = true;
            labelWeeklyHours.Location = new Point(0, 88);
            labelWeeklyHours.Name = "labelWeeklyHours";
            labelWeeklyHours.Size = new Size(100, 15);
            labelWeeklyHours.Text = "Weekly hours";
            labelWeeklyHours.TabIndex = 20;
            // 
            // textBoxWeeklyHours
            // 
            textBoxWeeklyHours.Location = new Point(120, 85);
            textBoxWeeklyHours.Name = "textBoxWeeklyHours";
            textBoxWeeklyHours.Size = new Size(200, 23);
            textBoxWeeklyHours.TabIndex = 21;
            // 
            // labelHoursHint
            // 
            labelHoursHint.AutoSize = true;
            labelHoursHint.ForeColor = SystemColors.GrayText;
            labelHoursHint.Location = new Point(330, 88);
            labelHoursHint.Name = "labelHoursHint";
            labelHoursHint.Size = new Size(200, 15);
            labelHoursHint.Text = "FullTime: 25-40, PartTime: 1-24";
            labelHoursHint.TabIndex = 22;
            // 
            // labelStallName
            // 
            labelStallName.AutoSize = true;
            labelStallName.Location = new Point(0, 8);
            labelStallName.Name = "labelStallName";
            labelStallName.Size = new Size(100, 15);
            labelStallName.Text = "Stall name";
            labelStallName.TabIndex = 23;
            // 
            // textBoxStallName
            // 
            textBoxStallName.Location = new Point(120, 5);
            textBoxStallName.Name = "textBoxStallName";
            textBoxStallName.Size = new Size(280, 23);
            textBoxStallName.TabIndex = 24;
            // 
            // labelCategories
            // 
            labelCategories.AutoSize = true;
            labelCategories.Location = new Point(0, 48);
            labelCategories.Name = "labelCategories";
            labelCategories.Size = new Size(100, 15);
            labelCategories.Text = "Product categories";
            labelCategories.TabIndex = 25;
            // 
            // textBoxCategories
            // 
            textBoxCategories.Location = new Point(120, 45);
            textBoxCategories.Name = "textBoxCategories";
            textBoxCategories.Size = new Size(280, 23);
            textBoxCategories.TabIndex = 26;
            // 
            // labelCategoriesHint
            // 
            labelCategoriesHint.AutoSize = true;
            labelCategoriesHint.ForeColor = SystemColors.GrayText;
            labelCategoriesHint.Location = new Point(120, 72);
            labelCategoriesHint.Name = "labelCategoriesHint";
            labelCategoriesHint.Size = new Size(200, 15);
            labelCategoriesHint.Text = "Separate categories with commas, e.g. Burgers, Drinks";
            labelCategoriesHint.TabIndex = 27;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(230, 335);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 32);
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            buttonSave.TabIndex = 28;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(340, 335);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 32);
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.TabIndex = 29;
            // 
            // FormPersonEdit
            // 
            AcceptButton = buttonSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = buttonCancel;
            ClientSize = new Size(460, 385);
            panelPerformer.Controls.Add(labelFee);
            panelPerformer.Controls.Add(textBoxFee);
            panelPerformer.Controls.Add(labelGenres);
            panelPerformer.Controls.Add(textBoxGenres);
            panelPerformer.Controls.Add(labelGenresHint);
            panelCrew.Controls.Add(labelHourlyRate);
            panelCrew.Controls.Add(textBoxHourlyRate);
            panelCrew.Controls.Add(labelEmploymentType);
            panelCrew.Controls.Add(comboBoxEmploymentType);
            panelCrew.Controls.Add(labelWeeklyHours);
            panelCrew.Controls.Add(textBoxWeeklyHours);
            panelCrew.Controls.Add(labelHoursHint);
            panelVendor.Controls.Add(labelStallName);
            panelVendor.Controls.Add(textBoxStallName);
            panelVendor.Controls.Add(labelCategories);
            panelVendor.Controls.Add(textBoxCategories);
            panelVendor.Controls.Add(labelCategoriesHint);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(panelVendor);
            Controls.Add(panelCrew);
            Controls.Add(panelPerformer);
            Controls.Add(textBoxPhone);
            Controls.Add(labelPhone);
            Controls.Add(textBoxEmail);
            Controls.Add(labelEmail);
            Controls.Add(textBoxFullName);
            Controls.Add(labelFullName);
            Controls.Add(comboBoxRole);
            Controls.Add(labelRole);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPersonEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormPersonEdit";
            panelPerformer.ResumeLayout(false);
            panelPerformer.PerformLayout();
            panelCrew.ResumeLayout(false);
            panelCrew.PerformLayout();
            panelVendor.ResumeLayout(false);
            panelVendor.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelRole;
        private ComboBox comboBoxRole;
        private Label labelFullName;
        private TextBox textBoxFullName;
        private Label labelEmail;
        private TextBox textBoxEmail;
        private Label labelPhone;
        private TextBox textBoxPhone;
        private Panel panelPerformer;
        private Panel panelCrew;
        private Panel panelVendor;
        private Label labelFee;
        private TextBox textBoxFee;
        private Label labelGenres;
        private TextBox textBoxGenres;
        private Label labelGenresHint;
        private Label labelHourlyRate;
        private TextBox textBoxHourlyRate;
        private Label labelEmploymentType;
        private ComboBox comboBoxEmploymentType;
        private Label labelWeeklyHours;
        private TextBox textBoxWeeklyHours;
        private Label labelHoursHint;
        private Label labelStallName;
        private TextBox textBoxStallName;
        private Label labelCategories;
        private TextBox textBoxCategories;
        private Label labelCategoriesHint;
        private Button buttonSave;
        private Button buttonCancel;
    }
}

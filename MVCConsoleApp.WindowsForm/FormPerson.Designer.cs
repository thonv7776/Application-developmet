namespace MVCConsoleApp.WindowsForm
{
    partial class FormPerson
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
            labelTitle = new Label();
            labelFilterRole = new Label();
            comboBoxFilterRole = new ComboBox();
            labelSearch = new Label();
            textBoxSearch = new TextBox();
            buttonRefresh = new Button();
            dataGridViewPeopleList = new DataGridView();
            buttonAdd = new Button();
            buttonEdit = new Button();
            buttonDelete = new Button();
            labelCount = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPeopleList).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            labelTitle.Location = new Point(12, 9);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(380, 30);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Music Festival - People Manager";
            // 
            // labelFilterRole
            // 
            labelFilterRole.AutoSize = true;
            labelFilterRole.Location = new Point(14, 57);
            labelFilterRole.Name = "labelFilterRole";
            labelFilterRole.Size = new Size(79, 15);
            labelFilterRole.TabIndex = 1;
            labelFilterRole.Text = "Filter by role:";
            // 
            // comboBoxFilterRole
            // 
            comboBoxFilterRole.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilterRole.FormattingEnabled = true;
            comboBoxFilterRole.Location = new Point(100, 54);
            comboBoxFilterRole.Name = "comboBoxFilterRole";
            comboBoxFilterRole.Size = new Size(150, 23);
            comboBoxFilterRole.TabIndex = 2;
            comboBoxFilterRole.SelectedIndexChanged += comboBoxFilterRole_SelectedIndexChanged;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(280, 57);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(113, 15);
            labelSearch.TabIndex = 3;
            labelSearch.Text = "Search name / email:";
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(400, 54);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(220, 23);
            textBoxSearch.TabIndex = 4;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Location = new Point(635, 52);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(90, 27);
            buttonRefresh.TabIndex = 5;
            buttonRefresh.Text = "Reset";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // dataGridViewPeopleList
            // 
            dataGridViewPeopleList.AllowUserToAddRows = false;
            dataGridViewPeopleList.AllowUserToDeleteRows = false;
            dataGridViewPeopleList.AllowUserToResizeRows = false;
            dataGridViewPeopleList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPeopleList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPeopleList.Location = new Point(14, 92);
            dataGridViewPeopleList.MultiSelect = false;
            dataGridViewPeopleList.Name = "dataGridViewPeopleList";
            dataGridViewPeopleList.ReadOnly = true;
            dataGridViewPeopleList.RowHeadersVisible = false;
            dataGridViewPeopleList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPeopleList.Size = new Size(1020, 380);
            dataGridViewPeopleList.TabIndex = 6;
            // 
            // buttonAdd
            // 
            buttonAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonAdd.Location = new Point(14, 488);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(100, 32);
            buttonAdd.TabIndex = 7;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonEdit.Location = new Point(124, 488);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(100, 32);
            buttonEdit.TabIndex = 8;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = true;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDelete.Location = new Point(234, 488);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(100, 32);
            buttonDelete.TabIndex = 9;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // labelCount
            // 
            labelCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            labelCount.AutoSize = true;
            labelCount.Location = new Point(940, 497);
            labelCount.Name = "labelCount";
            labelCount.Size = new Size(60, 15);
            labelCount.TabIndex = 11;
            labelCount.Text = "Records: 0";
            // 
            // FormPerson
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 540);
            Controls.Add(labelCount);
            Controls.Add(buttonDelete);
            Controls.Add(buttonEdit);
            Controls.Add(buttonAdd);
            Controls.Add(dataGridViewPeopleList);
            Controls.Add(buttonRefresh);
            Controls.Add(textBoxSearch);
            Controls.Add(labelSearch);
            Controls.Add(comboBoxFilterRole);
            Controls.Add(labelFilterRole);
            Controls.Add(labelTitle);
            MinimumSize = new Size(900, 400);
            Name = "FormPerson";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Music Festival - People Manager";
            ((System.ComponentModel.ISupportInitialize)dataGridViewPeopleList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelFilterRole;
        private ComboBox comboBoxFilterRole;
        private Label labelSearch;
        private TextBox textBoxSearch;
        private Button buttonRefresh;
        private DataGridView dataGridViewPeopleList;
        private Button buttonAdd;
        private Button buttonEdit;
        private Button buttonDelete;
        private Label labelCount;
    }
}

using MVCConsoleApp.BusinessLogic.Common;
using MVCConsoleApp.BusinessLogic.Services;
using MVCConsoleApp.Data.Entities;

namespace MVCConsoleApp.WindowsForm
{
    // The main window of the program.
    // It shows the list of people, a role filter, a search box and the buttons Add, Edit and Delete.
    // This Form has no SQL and no rules. It only shows data and calls the controllers.
    public partial class FormPerson : Form
    {
        // The controller for people.
        private readonly PersonController _controller = new PersonController();
        // The controller for roles. We use it for the role filter.
        private readonly PersonRoleController _roleController = new PersonRoleController();

        // true while the window is starting.
        // We do not reload the table before the window is ready.
        private bool _isInitializing = true;

        // ----- Start of the window -----
        // The constructor runs one time, when the window is created.
        public FormPerson()
        {
            // Made by Visual Studio: it creates the buttons, boxes and the table.
            InitializeComponent();
            // Make the columns of the table.
            InitializeGridView();
            // Fill the role filter.
            InitializeFilterComboBox();

            // The window is ready now.
            _isInitializing = false;
            // Show the people in the table.
            LoadData();
        }

        // Make the columns. DataPropertyName is the name of the property in the Person class.
        private void InitializeGridView()
        {
            // We make the columns ourselves.
            dataGridViewPeopleList.AutoGenerateColumns = false;
            // Remove the old columns.
            dataGridViewPeopleList.Columns.Clear();

            // Column: PersonID
            dataGridViewPeopleList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "PersonID",
                DataPropertyName = "Id",
                Width = 70
            });
            // Column: Role
            dataGridViewPeopleList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PersonRoleName",
                HeaderText = "Role",
                DataPropertyName = "PersonRoleName",
                Width = 80
            });
            // Column: Name
            dataGridViewPeopleList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FullName",
                HeaderText = "Name",
                DataPropertyName = "FullName",
                Width = 170
            });
            // Column: Email
            dataGridViewPeopleList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Email",
                HeaderText = "Email",
                DataPropertyName = "Email",
                Width = 190
            });
            // Column: Telephone
            dataGridViewPeopleList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Telephone",
                HeaderText = "Telephone",
                DataPropertyName = "Telephone",
                Width = 110
            });
            // Column: Details. Each role writes its own text with GetDetails().
            dataGridViewPeopleList.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Details",
                HeaderText = "Details",
                DataPropertyName = "Details",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        // Put 'All' and the three roles in the role filter.
        private void InitializeFilterComboBox()
        {
            try
            {
                // Get the roles from the database.
                var roles = _roleController.GetAll();
                // Add an 'All' item at the top. Its id is 0 and it means no filter.
                roles.Insert(0, new PersonRole { Id = 0, Name = "All" });

                // DataSource = the list that the box shows.
                comboBoxFilterRole.DataSource = roles;
                // ValueMember = the value that we read (the id).
                comboBoxFilterRole.ValueMember = "Id";
                // DisplayMember = the text that the user sees.
                comboBoxFilterRole.DisplayMember = "Name";
            }
            // The database does not work: show a message.
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        // ----- Show the data -----
        // Read the people again and show them in the table.
        // It uses the role filter and the search text.
        private void LoadData()
        {
            // The window is not ready yet.
            if (_isInitializing) return;

            try
            {
                // null means all roles.
                int? roleId = null;
                // 0 is the 'All' item. A number above 0 is a real role.
                if (comboBoxFilterRole.SelectedValue is int selectedId && selectedId > 0)
                    roleId = selectedId;

                // Ask the controller. An empty search text means no text filter.
                List<Person> people = _controller.Search(roleId, textBoxSearch.Text.Trim());

                // Set null first, so the table is cleaned.
                dataGridViewPeopleList.DataSource = null;
                // Show the people in the table.
                dataGridViewPeopleList.DataSource = people;

                // Show the number of records.
                labelCount.Text = "Records: " + people.Count;
            }
            // The database does not work: show a message.
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        // Show a message box when the database does not work.
        private void ShowDatabaseError(Exception ex)
        {
            // MessageBox shows a small window with a message.
            MessageBox.Show("Cannot read data from the database." + Environment.NewLine + Environment.NewLine + ex.Message,
                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Get the person of the selected row. Return null if no row is selected.
        private Person? GetSelectedPerson()
        {
            // No row is selected.
            if (dataGridViewPeopleList.CurrentRow == null) return null;
            // DataBoundItem is the Person object of this row.
            return dataGridViewPeopleList.CurrentRow.DataBoundItem as Person;
        }

        // ----- What happens when the user does something -----
        // The user chose another role: show the list again.
       
        private void comboBoxFilterRole_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadData();
        }


        // The user typed in the search box: show the list again.
        private void textBoxSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadData();
        }

        // Reset button: clear the search box and choose 'All'.
        private void buttonRefresh_Click(object? sender, EventArgs e)
        {
            // This also calls LoadData().
            textBoxSearch.Text = "";
            comboBoxFilterRole.SelectedIndex = 0;
            LoadData();
        }

        // Add button: open the small window in add mode.
        private void buttonAdd_Click(object? sender, EventArgs e)
        {
            // null means add mode (empty boxes).
            using (var form = new FormPersonEdit(null))
            {
                // ShowDialog stops the main window until the small window is closed.
                // OK means that the person was saved, so show the list again.
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadData();
            }
        }

        // Edit button: open the small window in edit mode.
        private void buttonEdit_Click(object? sender, EventArgs e)
        {
            // Which row is selected?
            Person? selected = GetSelectedPerson();
            // No row is selected. Ask the user to choose one.
            if (selected == null)
            {
                // Tell the user what to do.
                MessageBox.Show("Please select a row first.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Read the person again. Maybe someone deleted him or her.
            Person? current = _controller.GetById(selected.Id);
            // The person does not exist any more.
            if (current == null)
            {
                MessageBox.Show("No record with PersonID " + selected.Id + " was found. The list will be reloaded.",
                    "Edit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadData();
                return;
            }

            // A person means edit mode (the boxes show his or her data).
            using (var form = new FormPersonEdit(current))
            {
                // Saved: show the list again.
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadData();
            }
        }

        // Delete button: ask for a confirmation, then delete.
        private void buttonDelete_Click(object? sender, EventArgs e)
        {
            // Which row is selected?
            Person? selected = GetSelectedPerson();
            // No row is selected. Ask the user to choose one.
            if (selected == null)
            {
                // Tell the user what to do.
                MessageBox.Show("Please select a row first.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // The coursework needs a question before a delete.
            DialogResult answer = MessageBox.Show(
                "Do you really want to delete " + selected.FullName + " (PersonID " + selected.Id + ")?",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            // The user chose No. Do nothing.
            if (answer != DialogResult.Yes) return;

            // Delete the person.
            OperationResult result = _controller.Delete(selected.Id);
            // Show the message from the controller.
            MessageBox.Show(result.Message, "Delete",
                MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            LoadData();
        }
    }
}

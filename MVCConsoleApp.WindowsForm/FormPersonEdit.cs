using MVCConsoleApp.BusinessLogic.Common;
using MVCConsoleApp.BusinessLogic.Services;
using MVCConsoleApp.Data.Common;
using MVCConsoleApp.Data.Entities;

namespace MVCConsoleApp.WindowsForm
{
    // The small window to add or to edit a person.
    // FormPersonEdit(null) = add mode. FormPersonEdit(person) = edit mode.
    // It shows only the boxes of the chosen role. The controller checks the data, not this window.
    public partial class FormPersonEdit : Form
    {
        // The controllers for people and roles.
        private readonly PersonController _controller = new PersonController();
        private readonly PersonRoleController _roleController = new PersonRoleController();

        // null = add mode. A person = edit mode.
        private readonly Person? _existing;

        // The constructor runs when the window is created.
        public FormPersonEdit(Person? existing)
        {
            // Made by Visual Studio: it creates the boxes and the buttons.
            InitializeComponent();
            _existing = existing;

            // Fill the Role box.
            InitializeRoleComboBox();
            // Fill the FullTime / PartTime box.
            InitializeEmploymentComboBox();

            // Add mode or edit mode?
            if (_existing == null)
            {
                // The title of the window.
                Text = "Add a new record";
            }
            else
            {
                Text = "Edit record (PersonID " + _existing.Id + ")";
                // Edit mode: put the data of the person in the boxes.
                FillForm(_existing);
            }
            // Show only the boxes of the chosen role.
            ShowRolePanel();
        }

        // Fill the Role box with the roles from the database.
        private void InitializeRoleComboBox()
        {
            try
            {
                // The roles are the list of the box.
                comboBoxRole.DataSource = _roleController.GetAll();
                // The box gives the role id as its value, and it shows the role name.
                comboBoxRole.ValueMember = "Id";
                comboBoxRole.DisplayMember = "Name";
            }
            // The database does not work: show a message.
            catch (Exception ex)
            {
                MessageBox.Show("Cannot read the roles from the database." + Environment.NewLine + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Fill the box with FullTime and PartTime.
        private void InitializeEmploymentComboBox()
        {
            comboBoxEmploymentType.Items.Clear();
            // Add the two choices.
            comboBoxEmploymentType.Items.Add("FullTime");
            comboBoxEmploymentType.Items.Add("PartTime");
            // FullTime is the first choice.
            comboBoxEmploymentType.SelectedIndex = 0;
        }

        // Edit mode: copy the data of the person into the boxes.
        private void FillForm(Person person)
        {
            // FromPerson changes all the values into text.
            PersonInput input = PersonInput.FromPerson(person);





            // Choose the role of this person.
            comboBoxRole.SelectedValue = input.RoleId;
            // A person can not change the role.
            comboBoxRole.Enabled = false;





            // Put each value in its box.
            textBoxFullName.Text = input.FullName;
            textBoxEmail.Text = input.Email;
            textBoxPhone.Text = input.Telephone;

            // Performer boxes.
            textBoxFee.Text = input.Fee;
            textBoxGenres.Text = input.Genres;

            // Crew boxes.
            textBoxHourlyRate.Text = input.HourlyRate;
            // Choose FullTime or PartTime.
            if (input.EmploymentType != "")
                comboBoxEmploymentType.SelectedItem = input.EmploymentType;
            textBoxWeeklyHours.Text = input.WeeklyHours;

            // Vendor boxes.
            textBoxStallName.Text = input.StallName;
            textBoxCategories.Text = input.ProductCategories;
        }

        // Get the id of the chosen role. Return 0 if nothing is chosen.
        private int GetSelectedRoleId()
        {
            return comboBoxRole.SelectedValue is int id ? id : 0;
        }




        // Each role has its own panel with its own boxes. Show only one panel.
        private void ShowRolePanel()
        {
            int roleId = GetSelectedRoleId();
            // A panel is visible only if its role is chosen.
            panelPerformer.Visible = (roleId == RoleIds.Performer);
            panelCrew.Visible = (roleId == RoleIds.Crew);
            panelVendor.Visible = (roleId == RoleIds.Vendor);
        }

        // The user chose another role: change the panel.
        private void comboBoxRole_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ShowRolePanel();
        }

        // Save button.
        // Step 1: collect the text. Step 2: the controller checks and saves. Step 3: show the result.
        private void buttonSave_Click(object? sender, EventArgs e)
        {
            // Step 1: put the text of the boxes in a PersonInput. Nothing is checked here.
            var input = new PersonInput
            {
                // 0 = new person. Otherwise the id of the person that we edit.
                Id = _existing == null ? 0 : _existing.Id,
                RoleId = GetSelectedRoleId(),
                FullName = textBoxFullName.Text,
                Email = textBoxEmail.Text,
                Telephone = textBoxPhone.Text
            };

            // Copy only the boxes of the chosen role.
            if (input.RoleId == RoleIds.Performer)
            {
                // Performer boxes.
                input.Fee = textBoxFee.Text;
                input.Genres = textBoxGenres.Text;
            }
            else if (input.RoleId == RoleIds.Crew)
            {
                // Crew boxes.
                input.HourlyRate = textBoxHourlyRate.Text;
                input.EmploymentType = comboBoxEmploymentType.Text;
                input.WeeklyHours = textBoxWeeklyHours.Text;
            }
            else if (input.RoleId == RoleIds.Vendor)
            {
                // Vendor boxes.
                input.StallName = textBoxStallName.Text;
                input.ProductCategories = textBoxCategories.Text;
            }

            // Step 2: add mode calls Create. Edit mode calls Update.
            OperationResult result = (_existing == null)
                ? _controller.Create(input)
                : _controller.Update(input);

            // Step 3: show the result.
            if (result.Success)
            {
                // Tell the user that it worked.
                MessageBox.Show(result.Message, "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Close the window. The main window shows the list again.
                DialogResult = DialogResult.OK;
            }
            else
            {
                // There are problems: stay in this window so the user can fix them.
                MessageBox.Show(result.Message, "Please check the data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

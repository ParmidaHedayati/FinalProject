using ApplicationService.Services;
using ApplicationService.Dtos.PersonDtos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace View.FormPerson
{
    public partial class PersonForm2 : Form
    {
        private readonly PersonApplicationService _personApplicationService;
        private bool FlagEdit = false;
        private PutPersonDto OldPerson;

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private DataGridView dgvPerson;
        private Button btnPost;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;

        public PersonForm2()
        {
            InitializeComponent();

            _personApplicationService = new PersonApplicationService();

            BuildInterface();
            RefreshPersons();
        }

        private void BuildInterface()
        {
            Text = "Person Management";
            Size = new Size(800, 550);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblFirstName = new Label();
            lblFirstName.Text = "First Name:";
            lblFirstName.Location = new Point(20, 20);
            lblFirstName.AutoSize = true;

            txtFirstName = new TextBox();
            txtFirstName.Location = new Point(110, 17);
            txtFirstName.Width = 180;

            Label lblLastName = new Label();
            lblLastName.Text = "Last Name:";
            lblLastName.Location = new Point(320, 20);
            lblLastName.AutoSize = true;

            txtLastName = new TextBox();
            txtLastName.Location = new Point(410, 17);
            txtLastName.Width = 180;

            btnPost = new Button();
            btnPost.Text = "Add Person";
            btnPost.Location = new Point(20, 60);
            btnPost.Click += btnPost_Click;

            btnEdit = new Button();
            btnEdit.Text = "Edit Selected";
            btnEdit.Location = new Point(130, 60);
            btnEdit.Enabled = false;
            btnEdit.Click += btnEdit_Click;

            btnDelete = new Button();
            btnDelete.Text = "Delete Selected";
            btnDelete.Location = new Point(250, 60);
            btnDelete.Enabled = false;
            btnDelete.Click += btnDelete_Click;

            btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(390, 60);
            btnRefresh.Click += btnRefresh_Click;

            dgvPerson = new DataGridView();
            dgvPerson.Location = new Point(20, 110);
            dgvPerson.Size = new Size(740, 370);
            dgvPerson.ReadOnly = true;
            dgvPerson.AllowUserToAddRows = false;
            dgvPerson.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPerson.MultiSelect = false;
            dgvPerson.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvPerson.SelectionChanged += dgvPerson_SelectionChanged;

            Controls.Add(lblFirstName);
            Controls.Add(txtFirstName);
            Controls.Add(lblLastName);
            Controls.Add(txtLastName);
            Controls.Add(btnPost);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(dgvPerson);
        }

        private void RefreshPersons()
        {
            dgvPerson.DataSource = null;
            dgvPerson.DataSource = _personApplicationService.GetAll();
        }

        private void btnPost_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter both names.");
                return;
            }

            if (!FlagEdit)
            {
                var dto = new PostPersonDto()
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim()
                };

                _personApplicationService.Post(dto);
            }
            else
            {
                var newPerson = new PutPersonDto()
                {
                    Id = OldPerson.Id,
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim()
                };

                _personApplicationService.Put(OldPerson, newPerson);

                FlagEdit = false;
                btnPost.Text = "Add Person";
                OldPerson = null;
            }

            txtFirstName.Clear();
            txtLastName.Clear();
            RefreshPersons();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPerson.CurrentRow == null)
                return;

            var person =
                dgvPerson.CurrentRow.DataBoundItem as GetPersonDto;

            if (person == null)
                return;

            OldPerson = new PutPersonDto()
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName
            };

            txtFirstName.Text = person.FirstName;
            txtLastName.Text = person.LastName;

            FlagEdit = true;
            btnPost.Text = "Save Changes";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPerson.CurrentRow == null)
                return;

            var person =
                dgvPerson.CurrentRow.DataBoundItem as GetPersonDto;

            if (person == null)
                return;

            var result = MessageBox.Show(
                "Delete this person?",
                "Confirm Delete",
                MessageBoxButtons.YesNo
            );

            if (result == DialogResult.Yes)
            {
                var list = new List<DeletePersonDto>();

                list.Add(new DeletePersonDto()
                {
                    Id = person.Id
                });

                _personApplicationService.Delete(list);
                RefreshPersons();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshPersons();
        }

        private void dgvPerson_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dgvPerson.SelectedRows.Count > 0;

            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }
    }
}

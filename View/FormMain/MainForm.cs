using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using View.FormPerson;
using View.FormProduct;

namespace View.FormMain
{
    public partial class MainForm : Form
    {
        private Button btnPerson;
        private Button btnProduct;

        public MainForm()
        {
            InitializeComponent();
            BuildInterface();
        }

        private void BuildInterface()
        {
            Text = "Management System";
            Size = new Size(450, 300);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label()
            {
                Text = "Management System",
                Location = new Point(110, 40),
                AutoSize = true,
                Font = new Font("Arial", 16, FontStyle.Bold)
            };

            btnPerson = new Button()
            {
                Text = "Manage Persons",
                Location = new Point(120, 110),
                Size = new Size(180, 40)
            };

            btnProduct = new Button()
            {
                Text = "Manage Products",
                Location = new Point(120, 170),
                Size = new Size(180, 40)
            };

            btnPerson.Click += (sender, e) =>
            {
                using (var form = new PersonForm2())
                {
                    form.ShowDialog();
                }
            };

            btnProduct.Click += (sender, e) =>
            {
                using (var form = new ProductForm())
                {
                    form.ShowDialog();
                }
            };

            Controls.Add(lblTitle);
            Controls.Add(btnPerson);
            Controls.Add(btnProduct);
        }
    }
}


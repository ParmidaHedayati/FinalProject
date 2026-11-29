using ApplicationService.Dtos.ProductDtos;
using ApplicationService.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace View.FormProduct
{
    public partial class ProductForm : Form
    {
        private readonly ProductApplicationService _productService;

        private bool FlagEdit = false;
        private PutProductDto OldProduct;

        private TextBox txtCode;
        private TextBox txtTitle;
        private TextBox txtUnitPrice;
        private TextBox txtQuantity;

        private DataGridView dgvProduct;

        private Button btnPost;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;

        public ProductForm()
        {
            InitializeComponent();

            _productService = new ProductApplicationService();

            BuildInterface();
            RefreshProducts();
        }

        private void BuildInterface()
        {
            Text = "Product Management";
            Size = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblCode = new Label()
            {
                Text = "Code:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            txtCode = new TextBox()
            {
                Location = new Point(100, 17),
                Width = 150
            };

            Label lblTitle = new Label()
            {
                Text = "Title:",
                Location = new Point(280, 20),
                AutoSize = true
            };

            txtTitle = new TextBox()
            {
                Location = new Point(350, 17),
                Width = 180
            };

            Label lblUnitPrice = new Label()
            {
                Text = "Unit Price:",
                Location = new Point(560, 20),
                AutoSize = true
            };

            txtUnitPrice = new TextBox()
            {
                Location = new Point(640, 17),
                Width = 150
            };

            Label lblQuantity = new Label()
            {
                Text = "Quantity:",
                Location = new Point(20, 60),
                AutoSize = true
            };

            txtQuantity = new TextBox()
            {
                Location = new Point(100, 57),
                Width = 150
            };

            btnPost = new Button()
            {
                Text = "Add Product",
                Location = new Point(280, 55),
                Width = 110
            };
            btnPost.Click += btnPost_Click;

            btnEdit = new Button()
            {
                Text = "Edit Selected",
                Location = new Point(400, 55),
                Width = 120,
                Enabled = false
            };
            btnEdit.Click += btnEdit_Click;

            btnDelete = new Button()
            {
                Text = "Delete Selected",
                Location = new Point(530, 55),
                Width = 120,
                Enabled = false
            };
            btnDelete.Click += btnDelete_Click;

            btnRefresh = new Button()
            {
                Text = "Refresh",
                Location = new Point(660, 55),
                Width = 100
            };
            btnRefresh.Click += btnRefresh_Click;

            dgvProduct = new DataGridView()
            {
                Location = new Point(20, 110),
                Size = new Size(880, 400),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvProduct.SelectionChanged += dgvProduct_SelectionChanged;

            Controls.Add(lblCode);
            Controls.Add(txtCode);
            Controls.Add(lblTitle);
            Controls.Add(txtTitle);
            Controls.Add(lblUnitPrice);
            Controls.Add(txtUnitPrice);
            Controls.Add(lblQuantity);
            Controls.Add(txtQuantity);

            Controls.Add(btnPost);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);

            Controls.Add(dgvProduct);
        }

        private void RefreshProducts()
        {
            dgvProduct.DataSource = null;
            dgvProduct.DataSource = _productService.GetAll();
        }

        private void ClearInputs()
        {
            txtCode.Clear();
            txtTitle.Clear();
            txtUnitPrice.Clear();
            txtQuantity.Clear();
        }

        private void btnPost_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCode.Text, out int code) ||
                string.IsNullOrWhiteSpace(txtTitle.Text) ||
                !decimal.TryParse(txtUnitPrice.Text, out decimal unitPrice) ||
                !int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Please enter valid product information.");
                return;
            }

            if (unitPrice < 0 || quantity < 0)
            {
                MessageBox.Show("Price and quantity cannot be negative.");
                return;
            }

            if (!FlagEdit)
            {
                var dto = new PostProductDto()
                {
                    Code = code,
                    Title = txtTitle.Text.Trim(),
                    UnitPrice = unitPrice,
                    Quantity = quantity
                };

                _productService.Post(dto);
            }
            else
            {
                var dto = new PutProductDto()
                {
                    Id = OldProduct.Id,
                    Code = code,
                    Title = txtTitle.Text.Trim(),
                    UnitPrice = unitPrice,
                    Quantity = quantity
                };

                _productService.Put(dto);

                FlagEdit = false;
                OldProduct = null;
                btnPost.Text = "Add Product";
            }

            ClearInputs();
            RefreshProducts();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow == null)
                return;

            var product =
                dgvProduct.CurrentRow.DataBoundItem as GetProductDto;

            if (product == null)
                return;

            OldProduct = new PutProductDto()
            {
                Id = product.Id,
                Code = product.Code,
                Title = product.Title,
                UnitPrice = product.UnitPrice,
                Quantity = product.Quantity
            };

            txtCode.Text = product.Code.ToString();
            txtTitle.Text = product.Title;
            txtUnitPrice.Text = product.UnitPrice.ToString();
            txtQuantity.Text = product.Quantity.ToString();

            FlagEdit = true;
            btnPost.Text = "Save Changes";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow == null)
                return;

            var product =
                dgvProduct.CurrentRow.DataBoundItem as GetProductDto;

            if (product == null)
                return;

            var result = MessageBox.Show(
                "Delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo
            );

            if (result == DialogResult.Yes)
            {
                _productService.Delete(new DeleteProductDto()
                {
                    Id = product.Id
                });

                ClearInputs();
                RefreshProducts();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearInputs();
            FlagEdit = false;
            OldProduct = null;
            btnPost.Text = "Add Product";
            RefreshProducts();
        }

        private void dgvProduct_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dgvProduct.CurrentRow != null;

            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }
    }
}


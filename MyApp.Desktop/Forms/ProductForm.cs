using MyApp.Desktop.DTOs;
using MyApp.Desktop.Services;

namespace MyApp.Desktop.Forms
{
    public partial class ProductForm : Form
    {
        private readonly ApiClient _apiClient = new ApiClient();

        public ProductForm()
        {
            InitializeComponent();
            _ = LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                List<GetProductDto>? products = await _apiClient.GetAllProducts();
                DisplayProducts(products ?? new List<GetProductDto>());
                lblStatus.Text = $"Loaded {lvProducts.Items.Count} product(s).";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Could not load products.";
                MessageBox.Show(ex.Message, "Products", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private CreateProductDto? BuildProduct()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                lblStatus.Text = "Enter a product name.";
                return null;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                lblStatus.Text = "Enter a valid price.";
                return null;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                lblStatus.Text = "Enter a valid quantity.";
                return null;
            }

            return new CreateProductDto
            {
                Name = txtProductName.Text.Trim(),
                Price = price,
                Quantity = quantity
            };
        }

        private int GetSelectedProductId()
        {
            if (lvProducts.SelectedItems.Count == 0)
            {
                lblStatus.Text = "Select a product first.";
                return 0;
            }

            return int.Parse(lvProducts.SelectedItems[0].Text);
        }

        private void DisplayProducts(IEnumerable<GetProductDto> products)
        {
            lvProducts.Items.Clear();

            foreach (GetProductDto product in products)
            {
                ListViewItem row = new ListViewItem(product.Id.ToString());
                row.SubItems.Add(product.Name);
                row.SubItems.Add(product.Price.ToString("0.00"));
                row.SubItems.Add(product.Quantity.ToString());
                lvProducts.Items.Add(row);
            }
        }

        private void ClearInputs()
        {
            txtProductName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            CreateProductDto? dto = BuildProduct();
            if (dto == null)
            {
                return;
            }

            try
            {
                List<GetProductDto>? products = await _apiClient.AddProduct(dto);
                DisplayProducts(products ?? new List<GetProductDto>());
                lblStatus.Text = "Product added.";
                ClearInputs();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Could not add product.";
                MessageBox.Show(ex.Message, "Add product", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = GetSelectedProductId();
            if (id == 0)
            {
                return;
            }

            CreateProductDto? dto = BuildProduct();
            if (dto == null)
            {
                return;
            }

            try
            {
                List<GetProductDto>? products = await _apiClient.UpdateProduct(id, dto);
                DisplayProducts(products ?? new List<GetProductDto>());
                lblStatus.Text = "Product updated.";
                ClearInputs();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Could not update product.";
                MessageBox.Show(ex.Message, "Update product", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            int id = GetSelectedProductId();
            if (id == 0)
            {
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Delete this product?",
                "Delete product",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                List<GetProductDto>? products = await _apiClient.DeleteProduct(id);
                DisplayProducts(products ?? new List<GetProductDto>());
                lblStatus.Text = "Product deleted.";
                ClearInputs();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Could not delete product.";
                MessageBox.Show(ex.Message, "Delete product", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadProductsAsync();
        }

        private void lvProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvProducts.SelectedItems.Count == 0)
            {
                return;
            }

            ListViewItem row = lvProducts.SelectedItems[0];
            txtProductName.Text = row.SubItems[1].Text;
            txtPrice.Text = row.SubItems[2].Text;
            txtQuantity.Text = row.SubItems[3].Text;
        }
    }
}

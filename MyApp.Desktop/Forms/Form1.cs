
using MyApp.Desktop.DTOs;
using MyApp.Desktop.Services;
using System.Net.Http;

namespace MyApp.Desktop.Forms
{
    public partial class Form1 : Form
    {
        private readonly ApiClient apiClient = new ApiClient();

        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            using ProductForm productForm = new ProductForm();
            productForm.ShowDialog();
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            // Check whether the fields are empty
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblStatus.Text = "Please enter username and password.";
                return;
            }

            btnRegister.Enabled = false;
            lblStatus.Text = "Registering...";

            try
            {
                // Create registration object
                RegisterDto dto = new RegisterDto();

                dto.Username = txtUsername.Text.Trim();
                dto.Password = txtPassword.Text;

                // Send registration information to API
                AuthResponseDto? auth = await apiClient.Register(dto);

                // Check API response
                if (auth != null && auth.Success)
                {
                    lblStatus.Text = auth.Message;
                    txtPassword.Clear();
                }
                else
                {
                    lblStatus.Text = auth?.Message ?? "Registration failed.";
                }
            }
            catch (HttpRequestException ex)
            {
                lblStatus.Text = "Could not connect to the API.";
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Registration failed.";
                MessageBox.Show(ex.Message);
            }
            finally
            {
                btnRegister.Enabled = true;
            }
        }
    }
}

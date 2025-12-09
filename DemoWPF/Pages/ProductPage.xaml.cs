using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DemoWPF.Model;
using DemoWPF.UserControlsElements;
using Newtonsoft.Json;

namespace DemoWPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private static readonly HttpClient client = new HttpClient();
        public ProductPage()
        {
            InitializeComponent();
            LoadProducts();
        }
        private async void LoadProducts()
        {
            try
            {
                string url = "http://localhost:7147/api/Product/ProductList";
                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string responseResult = await response.Content.ReadAsStringAsync();
                    var productResult = JsonConvert.DeserializeObject<List<Product>>(responseResult);
                    listProduct.ItemsSource = productResult;
                }
                else
                {
                    MessageBox.Show("К сожалению, товары не загрузились", "Ошибка сервера");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке товаров: {ex.Message}", "Ошибка");
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AuthorizationPage());
        }
    }
}

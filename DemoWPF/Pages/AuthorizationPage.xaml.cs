using DemoWPF.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DemoWPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationPage.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        private static readonly HttpClient client = new HttpClient();
        public AuthorizationPage()
        {
            InitializeComponent();
        }

        //Авторизация пользователя
        private async void btnAuthorization_Click(object sender, RoutedEventArgs e)
        {
            string url = $"http://localhost:7147/api/User/Authorization?login={tbxLogin.Text}&password={pbPassword.Password}";
            var oldUser = new User
            {
                Login = tbxLogin.Text,
                Password = pbPassword.Password ?? tbxShowPassword.Text
            };
            var json = JsonConvert.SerializeObject(oldUser); 
            var content = new StringContent(json, Encoding.UTF8, "application/json"); 
            try
            {
                HttpResponseMessage response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    User user = JsonConvert.DeserializeObject<User>(response.Content.ReadAsStringAsync().Result);
                    MessageBox.Show("Вы успешно вошли в систему!", "Оповещение", MessageBoxButton.OK, MessageBoxImage.Information);
                    Manager.MainFrame.Navigate(new ProfilePage(user));
                }
                else
                {
                    MessageBox.Show("Произошли неполадки, вы не смогли войти в систему!", "Оповещение");
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"HTTP Request Error: {ex.Message}");
            }
        }

        // Показать пароль
        private void cbxShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            tbxShowPassword.Visibility = Visibility.Visible;
            pbPassword.Visibility = Visibility.Hidden;
            tbxShowPassword.Text = pbPassword.Password;
        }

        // Скрыть пароль
        private void cbxShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            tbxShowPassword.Visibility = Visibility.Hidden;
            pbPassword.Visibility = Visibility.Visible;
            pbPassword.Password = tbxShowPassword.Text;
        }

        // Гостевой режим
        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductPage());
        }

        // Ссылка на страницу Регистрации (Нет аккаунта? Зарегистрироваться)
        private void hlRegistration_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegistrationPage());
        }
    }
}

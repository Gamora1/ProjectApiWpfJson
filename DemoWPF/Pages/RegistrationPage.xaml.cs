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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DemoWPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegistrationPage.xaml
    /// </summary>
    public partial class RegistrationPage : Page
    {   
        private static readonly HttpClient client = new HttpClient();

        public RegistrationPage()
        {
            InitializeComponent();
        }

        //Регистрация пользователя
        private async void btnRegistration_Click(object sender, RoutedEventArgs e)
        {
            string passwordUser = pbPassword.Password ?? tbxShowPasswordCheck.Text;
            string passwordUserCheck = pbPasswordCheck.Password ?? tbxShowPassword.Text;
            if (tbxSurname.Text == "" || tbxName.Text == "" || tbxPatronymic.Text == "" || tbxLogin.Text == "" ||
            passwordUser == "" || passwordUserCheck == "")
            {
                MessageBox.Show("Заполните все поля!", "Оповещение");
                return;
            }
            else
            {

                string url = "http://localhost:7147/api/User/Registration";
                if (passwordUser != passwordUserCheck)
                {
                    MessageBox.Show("Необходимо подтвердить пароль!", "Оповещение");
                    return;
                }
                User newUser = new User
                {
                    Surname = tbxSurname.Text,
                    Name = tbxName.Text,
                    Patronymic = tbxPatronymic.Text,
                    Login = tbxLogin.Text,
                    Password = passwordUser,
                    ImageUser = "user-default.png",
                    Status = "Активен"
                };
                var json = JsonConvert.SerializeObject(newUser);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                try
                {
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Вы успешно зарегистрировались в системе!");
                        Manager.MainFrame.Navigate(new ProfilePage(newUser));
                    }
                    else
                    {
                        MessageBox.Show("Данный логин уже занят другим пользователем в системе!");
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"HTTP Request Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Прочие ошибки: {ex.Message}");
                }
            }
        }

        // Показать пароль для первого поля
        private void cbxPassword_Checked(object sender, RoutedEventArgs e)
        {
            tbxShowPassword.Visibility = Visibility.Visible;
            pbPassword.Visibility = Visibility.Collapsed;
            tbxShowPassword.Text = pbPassword.Password;
        }

        // Скрыть пароль для первого поля
        private void cbxPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            pbPassword.Visibility = Visibility.Visible;
            tbxShowPassword.Visibility = Visibility.Collapsed;
            pbPassword.Password = tbxShowPassword.Text;
        }

        // Показать пароль для второго поля (подтверждение)
        private void cbxPasswordCheck_Checked(object sender, RoutedEventArgs e)
        {
            tbxShowPasswordCheck.Visibility = Visibility.Visible;
            pbPasswordCheck.Visibility = Visibility.Hidden;
            tbxShowPasswordCheck.Text = pbPasswordCheck.Password;
        }

        // Скрыть пароль для второго поля (подтверждение)
        private void cbxPasswordCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            pbPasswordCheck.Visibility = Visibility.Visible;
            tbxShowPasswordCheck.Visibility = Visibility.Hidden;
            pbPasswordCheck.Password = tbxShowPasswordCheck.Text;
        }
        // Ссылка на страницу Авторизации (Есть аккаунт? Войти)
        private void hlAuthorization_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthorizationPage());
        }
    }
}

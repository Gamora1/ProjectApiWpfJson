using DemoWPF.Model;
using Newtonsoft.Json;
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
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MessageBox = System.Windows.MessageBox;

namespace DemoWPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        private static readonly HttpClient client = new HttpClient();
        private User user;

        public ProfilePage(User users)
        {
            InitializeComponent();
            user = users;
            LoadWindowUser();
        }

        //Редактирование пользователя
        private async void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            //Отправка запроса к API на редактирование пользователя
            string url = "http://localhost:7147/api/User/EditUser";
            string passwordUserNew = pbPasswordNew.Password ?? tbxShowPasswordNew.Text;
            string passwordUserOld = pbPasswordOld.Password ?? tbxShowPasswordOld.Text;
            string passwordUserChange = "";
            if (passwordUserNew != "")
            {
                if (passwordUserOld == "")
                {
                    MessageBox.Show("При изменении пароля необходимо ввести старый пароль!", "Ошибка");
                    return;
                }
                else if (passwordUserOld != user.Password)
                {
                    MessageBox.Show("Вы ввели неправильный старый пароль!", "Ошибка");
                    return;
                }
                else if (passwordUserNew == passwordUserOld)
                {
                    MessageBox.Show("Новый пароль не должен совпадать со старым паролем!", "Ошибка");
                    return;
                }
                passwordUserChange = passwordUserNew;
            }
            else if (passwordUserNew == "" && passwordUserOld != "")
            {
                MessageBox.Show("Вы не ввели новый пароль!", "Ошибка");
                passwordUserChange = user.Password;
                return;
            }
            User oldUser = new User
            {
                Id = user.Id,
                Surname = tbxSurname.Text,
                Name = tbxName.Text,
                Patronymic = tbxPatronymic.Text,
                ImageUser = lImage.Content == null ? user.ImageUser : lImage.Content.ToString(),
                Login = tbxLogin.Text,
                Password = passwordUserChange != "" ? passwordUserChange : user.Password,
                Status = "Активен"
            };
            var json = JsonConvert.SerializeObject(oldUser);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                HttpResponseMessage response = await client.PutAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Вы успешно изменили данные в своём профиле!", "Оповещение", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    LoadWindowUser();
                }
                else
                {
                    MessageBox.Show("Произошли неполадки, вы не смогли отредактировать данные в личном профиле!", "Оповещение");
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"HTTP Request Error: {ex.Message}");
            }
        }
        //Заполнение/обновление данных в полях
        private async void LoadWindowUser()
        {

            string url = $"http://localhost:7147/api/User/UserLogin/{user.Login}";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string responseResult = await response.Content.ReadAsStringAsync();
                    var userLoad = JsonConvert.DeserializeObject<User>(responseResult);
                    user = userLoad;
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"HTTP Request Error: {ex.Message}");
            }
            tbxSurname.Text = user.Surname;
            tbxName.Text = user.Name;
            tbxPatronymic.Text = user.Patronymic;
            tbxLogin.Text = user.Login;
            iImageUser.Source = new BitmapImage(new Uri($"/Resources/usersRes/{user.ImageUser}", UriKind.RelativeOrAbsolute));
            pbPasswordNew.Password = "";
            pbPasswordOld.Password = "";
            tbxShowPasswordOld.Text = "";
            tbxShowPasswordNew.Text = "";
        }
        //Выход из профиля
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AuthorizationPage());
        }
        //Удаление пользователя с подтверждением
        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult msg = MessageBox.Show("Вы уверены, что хотите удалить свой профиль?", "Оповещение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (msg == MessageBoxResult.Yes)
            {
                //Отправка запроса к API на удаление пользователя
                string url = $"http://localhost:7147/api/User/PutDeleteUser?id={user.Id}";
                try
                {
                    var json = JsonConvert.SerializeObject(user.Id);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PutAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Вы успешно удалили свой профиль!", "Оповещение", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        Manager.MainFrame.Navigate(new AuthorizationPage());
                    }
                    else
                    {
                        MessageBox.Show("Произошли неполадки, вы не смогли удалить свой профиль!", "Оповещение");
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"HTTP Request Error: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Спасибо, что выбрали наш сервис и не удалили свой профиль!", "Оповещение");
            }
        }
        // Показать/скрыть пароль для первого поля
        private void cbxPasswordOld_Checked(object sender, RoutedEventArgs e)
        {
            tbxShowPasswordOld.Visibility = Visibility.Visible;
            pbPasswordOld.Visibility = Visibility.Hidden;
            tbxShowPasswordOld.Text = pbPasswordOld.Password;
        }

        private void cbxPasswordOld_Unchecked(object sender, RoutedEventArgs e)
        {
            tbxShowPasswordOld.Visibility = Visibility.Hidden;
            pbPasswordOld.Visibility = Visibility.Visible;
            pbPasswordOld.Password = tbxShowPasswordOld.Text;
        }

        // Показать/скрыть пароль для второго поля
        private void cbxPasswordNew_Checked(object sender, RoutedEventArgs e)
        {
            tbxShowPasswordNew.Visibility = Visibility.Visible;
            pbPasswordNew.Visibility = Visibility.Hidden;
            tbxShowPasswordNew.Text = pbPasswordNew.Password;
        }

        private void cbxPasswordNew_Unchecked(object sender, RoutedEventArgs e)
        {
            tbxShowPasswordNew.Visibility = Visibility.Hidden;
            pbPasswordNew.Visibility = Visibility.Visible;
            pbPasswordNew.Password = tbxShowPasswordNew.Text;
        }
        //Кнопка для добавления фотографии
        private void btnImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.InitialDirectory = System.IO.Directory.GetCurrentDirectory().Substring(0, System.IO.Directory.GetCurrentDirectory().Length - 24) + @"Resources\";
            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;";
            if (openFile.ShowDialog() == DialogResult.OK)
            {   
                lImage.Content = openFile.SafeFileName;
            }
        }

        private void btnProductPage_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new ProductPage());
        }
    }
}

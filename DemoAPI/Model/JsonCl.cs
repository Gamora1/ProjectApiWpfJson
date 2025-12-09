using Newtonsoft.Json;

namespace DemoAPI.Model
{
    public class JsonCl
    {
        //Путь до файла
        static string pathUser = Environment.CurrentDirectory + "/Data/User.json";
        static string pathProduct = Environment.CurrentDirectory + "/Data/Product.json";
        //Метод для получения списка пользователей
        public static List<User> GetUser()
        {
            //Проверка наличия файла
            if (!File.Exists(pathUser))
            {
                File.WriteAllText(pathUser, "[]");
            }
            return JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(pathUser)) ?? new List<User>();
        }
        //Метод для получения списка продуктов
        public static List<Product> GetProduct()
        {
            //Проверка наличия файла
            if (!File.Exists(pathProduct))
            {
                File.WriteAllText(pathProduct, "[]");
            }
            return JsonConvert.DeserializeObject<List<Product>>(File.ReadAllText(pathProduct)) ?? new List<Product>();
        }
    }
}

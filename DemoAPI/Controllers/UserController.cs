using DemoAPI.Model;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Xml;
using Formatting = Newtonsoft.Json.Formatting;

namespace DemoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        // Путь до файла (json)
        string path = Environment.CurrentDirectory + "/Data/User.json";

        // Поиск пользователя по id
        [HttpGet("UserID/{id}")]
        public ActionResult<User> UserID(int id)
        {
            var userId = JsonCl.GetUser().FirstOrDefault(user => user.Id == id);
            return userId == null ? NotFound("Пользователь не найден.") : Ok(userId);
        }

        // Поиск пользователя по логину
        [HttpGet("UserLogin/{loginUser}")]
        public ActionResult<User> UserLogin(string loginUser)
        {
            var userLogin = JsonCl.GetUser().FirstOrDefault(user => user.Login == loginUser);
            return userLogin == null ? NotFound("Пользователь не найден.") : Ok(userLogin);
        }

        // Получение всех пользователей
        [HttpGet("UsersAll")]
        public ActionResult<User> UsersAll()
        {
            var user_all = JsonCl.GetUser().ToList();
            return Ok(user_all);
        }

        // Авторизация пользователя по логину и паролю
        [HttpPost("Authorization")]
        public ActionResult<User> Authorization(string login, string password)
        {
            var usersCheck = JsonCl.GetUser().FirstOrDefault(u => u.Login == login && u.Password == password);
            return usersCheck == null ? NotFound("Пользователь не найден.") : Ok(usersCheck);
        }

        // Регистрация пользователя
        [HttpPost("Registration")]
        public ActionResult<User> Registration(User user)
        {
            List<User> users = JsonCl.GetUser();
            //Проверка логина на уникальность
            var userCheck = JsonCl.GetUser().FirstOrDefault(u => u.Login.ToLower() == user.Login.ToLower());
            if (userCheck == null)
            {
                int maxId = users.Count > 0 ? users.Max(u => u.Id) : 0;
                user.Id = maxId + 1;
                users.Add(user);
                string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                System.IO.File.WriteAllText(path, newJson);
                return StatusCode(201, "Вы успешно зарегистрировались!");
            }
            else
            {
                return BadRequest("Пользователь с таким логином уже есть!");
            }
        }

        // Редактирование пользователей
        [HttpPut("EditUser")]
        public ActionResult<User> EditUser(User user)
        {
            List<User> users = JsonCl.GetUser();
            var user_old = users.FirstOrDefault(u => u.Id == user.Id);
            if (user_old != null)
            {
                bool loginExists = users.Any(u => u.Id != user.Id && u.Login == user.Login);
                if (loginExists)
                {
                    return BadRequest("Пользователь с таким логином уже существует!");
                }
                user_old.Surname = user.Surname;
                user_old.Name = user.Name;
                user_old.Patronymic = user.Patronymic;
                user_old.Login = user.Login;
                user_old.ImageUser = user.ImageUser;
                user_old.Password = user.Password;
                string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                System.IO.File.WriteAllText(path, newJson);
                return Ok("Вы успешно отредактировали данные!");
            }
            else
            {
                return NotFound("Пользователь не найден!");
            }
        }
        // Удаление пользователей
        [HttpDelete("DeleteUser")]
        public ActionResult<User> DeleteUser(int id)
        {
            List<User> users = JsonCl.GetUser();
            var userCheck = users.FirstOrDefault(user => user.Id == id);

            if (userCheck != null)
            {
                users.Remove(userCheck);
                string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                System.IO.File.WriteAllText(path, newJson);
                return Ok("Ваш профиль удалён!");
            }
            else
            {
                return NotFound("Пользователь не найден.");
            }
        }
        // Удаление пользователей (смена статуса)
        [HttpPut("PutDeleteUser")]
        public ActionResult<User> PutDeleteUser(int id)
        {
            List<User> users = JsonCl.GetUser();
            var userCheck = users.FirstOrDefault(user => user.Id == id);
            if (userCheck != null)
            {
                userCheck.Status = "Delete";
                string newJson = JsonConvert.SerializeObject(users, Formatting.Indented);
                System.IO.File.WriteAllText(path, newJson);
                return Ok("Ваш профиль удалён!");
            }
            else
            {
                return NotFound("Пользователь не найден.");
            }
        }
    }
}

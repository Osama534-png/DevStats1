using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using DevStats1.Models;


namespace DevStats1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                ViewBag.Error = "Lütfen bir kullanıcı adı girin.";
                return View();
            }

            using var client = new HttpClient();
            // GitHub API zorunlu olarak User-Agent başlığı ister
            client.DefaultRequestHeaders.Add("User-Agent", "DevStats1-MVC-App");

            var response = await client.GetAsync($"https://api.github.com/users/{username}");

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();

                // Gelen JSON'ı C# nesnemize çeviriyoruz (Büyük/küçük harf duyarlılığını kapatarak)
                var user = JsonSerializer.Deserialize<GitHubUser>(jsonString, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return View(user);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                ViewBag.Error = "Kullanıcı bulunamadı. Lütfen adı kontrol edin.";
            }
            else
            {
                ViewBag.Error = "API ile iletişimde bir hata oluştu.";
            }

            return View();
        }
    }
}
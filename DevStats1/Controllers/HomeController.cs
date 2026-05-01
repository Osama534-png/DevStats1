using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.RegularExpressions;
using DevStats1.Models;

namespace DevStats1.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _client;

        // JsonSerializerOptions her istekte yeniden oluşturulmak yerine
        // bir kez tanımlanıp tekrar tekrar kullanılıyor (performans).
        private static readonly JsonSerializerOptions _jsonOpts =
            new() { PropertyNameCaseInsensitive = true };

        // HttpClient, dependency injection ile dışarıdan veriliyor.
        // Bu sayede soket tükenmesi (socket exhaustion) problemi ortadan kalkar.
        public HomeController(HttpClient client)
        {
            _client = client;
            _client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "DevStats1-MVC-App");
            _client.Timeout = TimeSpan.FromSeconds(10);
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                ViewBag.Error = "Lütfen bir kullanıcı adı girin.";
                return View();
            }

            // GitHub kullanıcı adı formatı doğrulanıyor (harf, rakam, kısa çizgi; max 39 karakter).
            // Bu sayede geçersiz girdiler API'ye ulaşmadan reddedilir.
            if (!Regex.IsMatch(username, @"^[a-zA-Z0-9\-]{1,39}$"))
            {
                ViewBag.Error = "Geçersiz kullanıcı adı formatı. Yalnızca harf, rakam ve tire (-) kullanılabilir.";
                return View();
            }

            try
            {
                var response = await _client.GetAsync($"https://api.github.com/users/{username}");

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var user = JsonSerializer.Deserialize<GitHubUser>(jsonString, _jsonOpts);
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
            }
            catch (TaskCanceledException)
            {
                // Zaman aşımı (timeout) durumu yakalanıyor.
                ViewBag.Error = "İstek zaman aşımına uğradı. Lütfen tekrar deneyin.";
            }
            catch (HttpRequestException)
            {
                // Ağ hatası durumu yakalanıyor.
                ViewBag.Error = "Bağlantı hatası oluştu. İnternet bağlantınızı kontrol edin.";
            }

            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace DevStats1.Models
{
    public class GitHubUser
    {
        public string Login { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Avatar_Url { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public int Public_Repos { get; set; }
        public int Followers { get; set; }
        public int Following { get; set; }
    }
}

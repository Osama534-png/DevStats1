using System.Text.Json.Serialization;

namespace DevStats1.Models
{
    public class GitHubUser
    {
        public string Login { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("avatar_url")]
        public string AvatarUrl { get; set; } = string.Empty;

        public string Bio { get; set; } = string.Empty;

        [JsonPropertyName("public_repos")]
        public int PublicRepos { get; set; }

        public int Followers { get; set; }
        public int Following { get; set; }
    }
}

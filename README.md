# 📊 DevStats - Real-Time GitHub Profile Analyzer

DevStats is a lightweight, stateless ASP.NET Core MVC web application designed to consume the public GitHub REST API. It fetches real-time data about GitHub users and presents their profile statistics, repository counts, and follower metrics in a modern, responsive dashboard.

## 🚀 Key Features

* **Real-Time API Integration:** Communicates dynamically with the `api.github.com/users/{username}` endpoint.
* **Stateless Architecture:** No local database is required. The application fetches, deserializes, and presents the data on the fly.
* **Smart Error Handling:** Gracefully handles `404 Not Found` API responses and invalid inputs without crashing, providing user-friendly error messages.
* **Modern UI:** Built with Bootstrap 5, featuring a dark-themed, developer-friendly interface.

## 🛠️ Tech Stack & Concepts Demonstrated

* **Framework:** C#, .NET 8.0 / ASP.NET Core MVC
* **Data Handling:** JSON Serialization/Deserialization (`System.Text.Json`)
* **Networking:** Asynchronous HTTP Requests (`HttpClient`), HTTP Headers Management (User-Agent configuration).
* **Architecture:** Model-View-Controller (MVC), Data Transfer Objects (DTO).

## 💡 Engineering Notes

* **JSON Deserialization:** The raw JSON payload from GitHub is strongly typed into a custom C# `GitHubUser` model using `PropertyNameCaseInsensitive = true` to ensure seamless mapping between snake_case JSON properties and PascalCase C# properties.
* **API Security Compliance:** Implemented custom HTTP Request Headers (`User-Agent`) to comply with GitHub's strict API rate-limiting and security policies.

## ⚙️ Getting Started

### Prerequisites
* .NET SDK 6.0 or later
* Visual Studio 2022 / VS Code

### Installation & Run

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/Osama534-png/DevStats.git](https://github.com/Osama534-png/DevStats.git)
   cd DevStats
   ```

2. **Run the Application:**
   Since this is a stateless application, no database migrations are needed. Simply run:
   ```bash
   dotnet run
   ```
   *Or press `F5` in Visual Studio.*

3. **Usage:**
   Open your browser, enter any valid GitHub username (e.g., `Osama534-png`), and instantly view the profile analytics.


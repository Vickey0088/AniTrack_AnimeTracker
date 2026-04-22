
# 🎬 AniTrack - Your Ultimate Anime Companion

![.NET Core](https://img.shields.io/badge/.NET_Core-8.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-Core-3da639?style=for-the-badge&logo=nuget)
![MS SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-563D7C?style=for-the-badge&logo=bootstrap&logoColor=white)

**AniTrack** is a robust, full-stack MVC web application built with ASP.NET Core. It serves as a personal dashboard to track, manage, and rate your anime watch history. Say goodbye to forgetting which episode you were on!

-

## ✨ Key Features

* **Full CRUD Functionality:** Seamlessly Add, Read, Update, and Delete anime entries.
* **Progress Tracking:** Visually track your watch progress with dynamic progress bars calculating current vs. total episodes.
* **Status Categorization:** Organize your library using custom status badges (Watching, Completed, Plan to Watch, Dropped).
* **Rating System:** Rate your completed masterpieces out of 10.
* **Modern UI/UX:** A clean, responsive, card-based interface built with Bootstrap, featuring hover-lift animations and custom icons.
* **Data Persistence:** Integrated with Entity Framework Core and MS SQL Server for reliable data storage.

---

## 📸 Screenshots

<img width="1808" height="806" alt="Screenshot 2026-04-21 122527" src="https://github.com/user-attachments/assets/ba9d2e60-45d1-4155-8c4b-6b2754ab5de5" />
<img width="1827" height="862" alt="Screenshot 2026-04-21 122613" src="https://github.com/user-attachments/assets/a91cb744-486e-405c-95dd-652664d2bcf7" />
<img width="1826" height="864" alt="Screenshot 2026-04-21 122633" src="https://github.com/user-attachments/assets/75932945-b68e-4937-b919-1b606fd79b2a" />
<img width="1824" height="865" alt="Screenshot 2026-04-21 122700" src="https://github.com/user-attachments/assets/de1684e8-ce5c-4ff6-86ce-30d07aec2c07" />



| Dashboard / Watchlist | Add New Anime Form |


## 🛠️ Technology Stack

* **Backend:** ASP.NET Core MVC, C#
* **ORM:** Entity Framework Core
* **Database:** Microsoft SQL Server (LocalDB for development)
* **Frontend:** HTML5, CSS3, Bootstrap 5, Razor Views (`.cshtml`)
* **Icons & Fonts:** Bootstrap Icons, Google Fonts (Poppins)

---

## 🚀 Getting Started (Local Development)

Follow these steps to run this project on your local machine.

### Prerequisites
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download) (or later)
* Visual Studio 2022 (Recommended) or VS Code
* SQL Server Management Studio (SSMS)

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone [https://github.com/](https://github.com/)<Your-GitHub-Username>/AniTrack.git
   cd AniTrack
````

2.  **Update Connection String**
    Open `appsettings.json` and ensure the `DefaultConnection` string points to your local SQL Server instance.

    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AnimeTrackerDB;Trusted_Connection=True;MultipleActiveResultSets=true"
    }
    ```

3.  **Apply Database Migrations**
    Open the Package Manager Console in Visual Studio and run:

    ```powershell
    Update-Database
    ```

    *(Or using .NET CLI: `dotnet ef database update`)*

4.  **Run the Application**
    Press `F5` in Visual Studio or run the following command in your terminal:

    ```bash
    dotnet run
    ```

    Navigate to `https://localhost:7123` in your browser.

-----

## 🔮 Future Enhancements

  * [ ] Implement ASP.NET Core Identity for user authentication and multi-user support.
  * [ ] Integrate a public API (like Jikan/MyAnimeList API) to auto-fetch anime details and cover images.
  * [ ] Add advanced filtering and sorting options on the dashboard.

-----

## 👨‍💻 Author

**Vickey Yadav** *Software Engineer | B.Tech CSE (2022-2026)*

  * [LinkedIn](https://www.linkedin.com/in/vickey-yadav-1a08b324b/)
  * [GitHub]([https://www.google.com/search?q=https://github.com/%3CYour-GitHub-Username%3E](https://github.com/Vickey0088/AniTrack_AnimeTracker/))

-----

*If you liked this project, please give it a ⭐\!*

```
```

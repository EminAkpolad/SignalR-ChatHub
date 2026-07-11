#SignalR Chat Application

ASP.NET Core MVC + SignalR + Entity Framework Core kullanılarak yaptığım real-time chat uygulaması.

## Özellikler

- Gerçek zamanlı mesajlaşma (SignalR)
- Katmanlı Mimari
- Generic Repository
- Unit Of Work
- Entity Framework Core
- SQL Server
- Dependency Injection
- CRUD İşlemleri
- Bootstrap Arayüz

## Kullanılan Teknolojiler

- ASP.NET Core 8
- C#
- SignalR
- Entity Framework Core
- SQL Server
- Bootstrap 5

## Proje Yapısı

Controllers/
Data/
Hubs/
Models/
Repositories/
Services/
Views/

## Kurulum

```bash
dotnet restore
dotnet ef database update
dotnet run
```
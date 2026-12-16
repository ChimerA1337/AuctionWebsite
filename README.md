# AuctionWebsite

An online auction web application built with ASP.NET Core 8 (MVC), Entity Framework Core, MySQL, ASP.NET Core Identity, and AutoMapper.

Users can browse auctions, place bids, and create or edit their own auction listings. Account registration and login are handled through ASP.NET Core Identity.

## Features

- Browse a list of active auctions and view auction details
- Place bids on auctions
- Create new auctions and edit auction descriptions
- User registration and authentication (ASP.NET Core Identity)
- Persistent storage of auctions and bids via MySQL (Entity Framework Core)

## Tech Stack

- **.NET 8 / ASP.NET Core MVC**
- **Entity Framework Core** with MySQL (`MySql.EntityFrameworkCore`)
- **ASP.NET Core Identity** for user accounts
- **AutoMapper** for model/view-model mapping

## Project Structure

```
ProjectApp/
├── Core/            Domain models (Auction, Bid) and services (AuctionService)
├── Controllers/     MVC controllers (HomeController, AuctionsController)
├── Models/          View models for auctions and bids
├── Persistence/     EF Core DbContexts and repositories (MySQL)
├── Mappers/         AutoMapper profiles
└── Views/           Razor views
```

## Getting Started

1. Configure the database connection strings in `ProjectApp/appsettings.json` (`AuctionDbConnection` and `IdentityDbConnection`).
2. Apply the EF Core migrations to create the schema.
3. Run the app:

   ```bash
   dotnet run --project ProjectApp
   ```

## Authors

- **Kaleb Marx** (kalebm@kth.se) — major contributor: wrote large parts of the models, controllers, and core application logic across the project
- **Tim Sergelstam** (ttse@kth.se) — co-author


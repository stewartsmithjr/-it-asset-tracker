# IT Asset & Ticket Tracker

A web app for IT help desk teams to manage support tickets and the equipment they're about. Technicians can work through a ticket queue, assign and update tickets, and look up any device to see its full repair history.

**[Live demo](https://it-asset-ticket-tracker-ezc9g8azd5hff4cn.canadaeast-01.azurewebsites.net)** (the first load can take about a minute while the free database wakes up)

I built it from my experience working on a help desk, where knowing a device's past problems often helps solve the current one. All names, devices and tickets in the app are made-up sample data, so feel free to assign and update tickets in the demo.

## Screenshots

### Ticket queue

![Ticket queue showing tickets with color-coded statuses](docs/screenshots/ticket-queue.png)

### Ticket details

![Ticket details page with status and technician dropdowns](docs/screenshots/ticket-details.png)

### Asset details and ticket history

![Asset page showing a laptop's details and its past tickets](docs/screenshots/asset-details.png)

## Features

- **Ticket queue:** see every ticket with its asset, status, assigned technician and created date, and filter by status
- **Ticket details:** change a ticket's status and assign or unassign a technician
- **Asset pages:** look up a device by its asset tag to see its details and ticket history, newest first
- **Role switcher:** switch between employee, technician and manager to change which links show (a stand-in until login is added)

## Tech stack

| Layer | Technology |
|---|---|
| Front end | Angular 22, TypeScript, signals and `httpResource` |
| Back end | ASP.NET Core Web API on .NET 10, C# |
| Data | Entity Framework Core, SQL Server (LocalDB for development, Azure SQL Database for the live site) |
| Hosting | Azure App Service |
| Tests | xUnit with in-memory SQLite |

## How the live site works

- **One app:** the API also serves the built Angular files, so the front end and back end share one address.
- **Page refreshes:** any URL that isn't a file or an API route goes to Angular, so refreshing a ticket or asset page works.
- **Sleeping database:** the free Azure SQL database pauses when nobody is using it. The API retries the connection while it wakes up, and the ticket queue shows a loading message in the meantime.
- **Connection string:** it's stored in the App Service settings, not in this repo.

## Run it locally

### What you need

- Visual Studio with the **ASP.NET and web development** workload and the .NET 10 SDK
- SQL Server Express LocalDB
- A current LTS version of Node.js

### 1. Create the database

1. Clone this repo and open the `ItAssetTracker` solution in Visual Studio.
2. Go to **Tools > NuGet Package Manager > Package Manager Console**.
3. Set **Default project** to `ItAssetTracker.Api`, then run:

```powershell
Update-Database
```

This creates the tables and adds the sample data.

### 2. Start the API

Run `ItAssetTracker.Api` from Visual Studio using the **https** profile. It needs to be running at `https://localhost:7156`, which is where the front end sends its requests.

### 3. Start the front end

In a terminal, from the repo's root folder:

```bash
cd client
npm install
npm start
```

Then open <http://localhost:4200>. To see an asset with ticket history, go to <http://localhost:4200/assets/LT-0142>.

### Reset the sample data

> **Check your connection string first.** `Drop-Database` deletes whichever database the app is pointed at. If you've set a connection string in User Secrets, that's the one it will delete.

Stop the API, then run these in Package Manager Console:

```powershell
Drop-Database
Update-Database
```

## Run the tests

Use **Test > Run All Tests** in Visual Studio, or run this from the `ItAssetTracker` folder:

```bash
dotnet test
```

The tests cover the tickets controller: assigning and unassigning technicians, updating a ticket, and rejecting non-technicians, missing tickets and missing assets.

## Deploy an update

1. In the `client` folder, run `npm run build`.
2. Replace everything in `ItAssetTracker/ItAssetTracker.Api/wwwroot` with the contents of `client/dist/client/browser`.
3. In Visual Studio, publish `ItAssetTracker.Api` to Azure App Service.

## What's next

- An Azure DevOps pipeline to build, test and deploy automatically
- Unit tests for the assets and employees controllers
- A form for employees to submit tickets
- A manager dashboard for approving equipment replacements
- Microsoft Entra ID login to replace the role switcher

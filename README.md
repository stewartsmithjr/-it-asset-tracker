# IT Asset & Ticket Tracker

A web app for IT help desk teams to manage support tickets and the equipment they're about. Technicians can work through a ticket queue, assign and update tickets, and look up any device to see its full repair history.

I built it from my experience working on a help desk, where knowing a device's past problems often helps solve the current one. All names, devices and tickets in the app are made-up sample data.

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
| Data | Entity Framework Core, SQL Server LocalDB |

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

Stop the API, then run these in Package Manager Console:

```powershell
Drop-Database
Update-Database
```

## What's next

- Host it on Azure with an Azure DevOps pipeline
- Unit tests for the API
- A form for employees to submit tickets
- A manager dashboard for approving equipment replacements
- Microsoft Entra ID login to replace the role switcher

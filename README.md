# SemcoMes

A shop floor Manufacturing Execution System built with C#, ASP.NET Core MVC, Entity Framework Core, SQLite, and SignalR. I designed and built this application to unify daily production visibility, live Epicor Kinetic ERP job dispatching, operation routing, Andon escalation tracking, and automated SharePoint safety reporting across the Petit Jean (PTJ) and Morrilton (MOR) manufacturing plants.

![Plant Operations Dashboard](Images/dashboard_overview.png)

## Why I Built This

Managing daily production across multiple facilities often means jumping between disconnected spreadsheets, legacy ERP screens, and manual morning board updates. I wanted a single, fast web interface where supervisors, operators, and plant leadership can dispatch jobs to specific work cells, track sequential operation routing, monitor live cycle activity from Epicor, resolve shop floor Andon alerts in real time, and review SQCDP safety metrics without manual data entry.

## Core Modules & Capabilities

### Plant Overview & Supervisor Dispatch
* Supports both **PTJ** and **MOR** plant views from a unified operations dashboard.
* Supervisors pull open job orders from Epicor Kinetic BAQ endpoints into an unassigned dispatch queue and assign them directly to floor cells and starting operations.
* Uses **SignalR** websockets so board updates, job dispatches, and removals broadcast immediately to connected shop floor screens without page refreshes.

![Supervisor Dispatch & Plant Stats](Images/SupervisorStats.png)

### Operation Routing & Work Cell Structure
* Organizes each facility into production lines, physical work cells or stalls, and ordered operation sequences.
* Hydrates job operations and Bill of Materials items on demand from Epicor Kinetic when work is dispatched to the floor.

![Operation Routing Drilldown](Images/Operation_Routing.png)

### Live Epicor Kinetic Active Cycles
* Connects directly to Epicor Kinetic REST BAQ services (`Active_Cycle`) via typed `HttpClient` services.
* Runs a background polling worker backed by `IMemoryCache` to track active machine and cell cycles at PTJ and expose JSON endpoints for smooth two minute screen refreshes.

![Live Active Cycles Telemetry](Images/Active_Cycles.png)

### Real Time Andon Escalation & Resolution Logs
* Operators can trigger Andon alerts tied to a specific plant, work cell, and operation code whenever a bottleneck or issue occurs.
* Active alerts highlight immediately on the plant board and broadcast via SignalR so supervisors can respond quickly.
* Supervisors shut off alerts by logging a structured root cause resolution, keeping an auditable history of resolved downtime events across shifts.

![Active Andon Alerts](Images/Andons.png)

![Resolved Andon Root Cause Logs](Images/Andon_Logs.png)

### Automated SQCDP Safety & Incident Sync
* Tracks OSHA Recordables, Lost Time Injuries (LTI), First Aid events, Near Misses, and P.A.I.N. forms across both plants.
* Calculates live **Days Since Recordable / LTI** counters and color codes incident severity automatically.
* **Zero Touch Email Ingestion:** Because corporate SharePoint connector restrictions blocked direct API writes, I built a `MailKit` IMAP background service that polls an inbox for scheduled Power Automate CSV exports (`Safety_Incidents.csv`), parses RFC 4180 CSV rows and SharePoint JSON choice metadata, and upserts records by Incident Number.
* Includes a manual **Sync Email Now** trigger, direct CSV upload fallback, and interactive **Chart.js** analytics covering trailing twelve month trends, department breakdowns, and injury types.

![SQCDP Safety Board & Analytics](Images/Safety.png)

## Tech Stack

* **Backend:** C#, .NET 10, ASP.NET Core MVC, Entity Framework Core, SQLite
* **Real Time & Background Workers:** ASP.NET Core SignalR, `BackgroundService` (`IHostedService`), `IMemoryCache`
* **Integrations:** Epicor Kinetic REST API (BAQ), MailKit & MimeKit (IMAP CSV ingestion), Power Automate
* **Frontend:** Razor Views, Bootstrap 5, Chart.js, vanilla JavaScript

## Getting Started Locally

1. Clone the repository and open the `SemcoMes` project directory.
2. Configure your database connection string, Epicor BAQ credentials, and `SafetyEmail` IMAP settings inside `appsettings.json` or `.NET User Secrets`.
3. Apply the Entity Framework Core migrations to initialize the SQLite database:
   ```powershell
   dotnet ef database update
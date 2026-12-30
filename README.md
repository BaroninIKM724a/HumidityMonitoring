\# Humidity Monitoring



A web application for monitoring environmental humidity, calculating humidity states, and managing humidity measurements.



\## Project Overview



Humidity Monitoring is a coursework project developed using C# and ASP.NET Core.



The application allows users to:

\- Calculate the environmental state based on humidity percentage.

\- Receive recommendations based on the calculated humidity state.

\- Register and manage humidity devices.

\- Save and view humidity measurements.

\- Filter measurement history by humidity device.

\- Delete individual measurement records.



\## Humidity Classification



The application uses the following humidity ranges:



| Humidity Level | State |

|---|---|

| 0–39% | Dry |

| 40–60% | Normal |

| 61–100% | Humid |



Values outside the 0–100% range are considered invalid.



\## Architecture



The solution follows a layered architecture:



\- \*\*HumidityMonitoring.Domain\*\* — domain entities and enumerations.

\- \*\*HumidityMonitoring.Application\*\* — business logic, DTOs, interfaces, services, and AutoMapper configuration.

\- \*\*HumidityMonitoring.Infrastructure\*\* — Entity Framework Core, database context, and data access services.

\- \*\*HumidityMonitoring.API\*\* — ASP.NET Core Web API and controllers.

\- \*\*HumidityMonitoring.Client\*\* — Blazor WebAssembly client application.

\- \*\*HumidityMonitoring.Tests\*\* — automated unit tests.



\## Technologies



\- C#

\- .NET 10

\- ASP.NET Core Web API

\- Blazor WebAssembly

\- Entity Framework Core

\- SQLite

\- AutoMapper

\- xUnit

\- Moq

\- Coverlet

\- ReportGenerator



\## Database



The application uses SQLite and Entity Framework Core Code First.



The database contains two main entities:



\- `HumidityDevice`

\- `HumidityMeasurement`



A one-to-many relationship connects humidity devices with their measurements.



\## Testing



The project includes automated tests using xUnit and Moq.



Code coverage is measured using Coverlet and ReportGenerator.



\## Running the Project



1\. Install the .NET 10 SDK.

2\. Clone this repository.

3\. Open `HumidityMonitoring.slnx` in Visual Studio.

4\. Restore NuGet packages.

5\. Apply Entity Framework Core database migrations if required.

6\. Start the API and Blazor WebAssembly client projects.



\## Author



Coursework project — Humidity Monitoring.


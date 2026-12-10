# EventRegistration

## Technologies Used

- C# and .NET 8
- ASP.NET Core Web API
- ASP.NET Core MVC
- Avalonia
- Entity Framework Core
- SQL Server LocalDB
- Visual Studio

## Features

- Add, view, search, update, and delete attendees
- Add, view, search, update, and delete events
- Add, view, search, update, and delete venues
- Register attendees for events
- View and cancel registrations
- Prevent duplicate registrations
- View event types and application settings

## Project Structure

- EventRegistration.Services: Models, data access, business logic, and API controllers
- EventRegistration.Client.MVC: Web client
- EventRegistration.Client.Avalonia: Cross-platform desktop client

Requests follow this structure:

Client → API Controller → Business Layer → Data Layer → Database

## Database

The database contains six tables:

- Attendees
- Events
- Registrations
- Venues
- EventTypes
- Configurations

Registrations connects attendees and events in a many-to-many relationship. Each attendee can register for multiple events, and each event can have multiple attendees.

## Running the Project

1. Open the solution in Visual Studio with the .NET 8 SDK and SQL Server LocalDB installed.
2. Restore the NuGet packages.
3. Open Tools → NuGet Package Manager → Package Manager Console.
4. Set the default project to EventRegistration.Services.
5. Run:

   Update-Database

6. Check the API address in the Services project's Properties/launchSettings.json.
7. The clients currently use https://localhost:7048/. If your API uses a different address, update ApiBaseUrl in the MVC project's appsettings.json and the HttpClient address in Avalonia's MainWindow.axaml.cs.
8. Configure multiple startup projects to start the API and the client you want to use.
9. Run the solution.

The migration creates the tables and adds starting event types and an application setting. Attendees, venues, events, and registrations can be added through the clients.

## Testing

I tested the API using Swagger and tested the clients by adding, viewing, searching, editing, and deleting sample records. I also tested creating and canceling registrations and preventing duplicate registrations.

## Current Limitations

- The API must be running for either client to work.
- The desktop client uses numeric IDs when choosing related records.
- The MVC client does not have separate single-record views for attendees, events, venues, or registrations.
- The project runs locally and does not include user authentication.

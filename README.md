# Meeting Room Booking API

An ASP.NET Core Web API (.NET 10, EF Core, SQL Server) with Swagger for booking meeting rooms.

## Database setup

Requirements: .NET 10 SDK, SQL Server and `dotnet-ef` (`dotnet tool install --global dotnet-ef`).

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong!Passw0rd" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
cd MeetingRoomBookingAPI
dotnet user-secrets set "ConnectionStrings:Connection" "Server=localhost,1433;Database=MeetingRoomBooking;User=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True"
dotnet ef database update
```

The migration creates the tables and seeds two rooms: `1 – Conference Room A`, `2 – Conference Room B`.

## Running the application

```bash
dotnet run --launch-profile http
```

## Endpoints

| Method | Route | Responses |
|--------|-------|-----------|
| GET  | `/api/rooms` | 200 — list of rooms |
| GET  | `/api/rooms/{roomId}/bookings?date=YYYY-MM-DD` | 200 — active bookings for the day, 404 — room not found |
| POST | `/api/bookings` | 201 — created, 400, 409 — overlap |
| GET  | `/api/bookings/{id}` | 200, 404 |
| POST | `/api/bookings/{id}/cancel` | 200 — cancelled, 404 |

`POST /api/bookings` request body:

```json
{ "roomId": 1, "title": "Sprint planning", "startUtc": "2027-01-15T10:00:00Z", "endUtc": "2027-01-15T11:00:00Z" }
```

## Tests

Integration tests (xUnit + `WebApplicationFactory`) are in `MeetingRoomBookingTest`. `ApiFactory` replaces
SQL Server with SQLite; each test gets its own clean database.

- `GetRooms_ReturnsSeededRooms` — returns the seeded rooms
- `CreateBooking_EndBeforeStart_ReturnsBadRequest` — invalid time range → 400
- `CreateBooking_RespectsOverlapRules` — overlap → 409, back-to-back → 201
- `CancelBooking_FreesSlot_AndHidesItFromSchedule` — cancelling frees the slot and removes the booking from the schedule

```bash
dotnet test
```

# AI usage

Prompts were written in Ukrainian; an English translation is given under each one.

1. **Goal:** understand the integration test code well enough to explain what each line does
   > xplain this code to me as a beginner, line by line, so I understand it and can explain what it does.

   **Result:** received a step-by-step explanation of every line: how `WebApplicationFactory` works, `PostAsJsonAsync` / `GetFromJsonAsync`, the `[Fact]` attribute, `Assert`, the null-forgiving operator `!`, and the back-to-back booking edge case. After the explanation, I reviewed and ran the tests myself.

2. **Goal:** get a breakdown of the assignment requirements
   > I just need a breakdown of the required functionality.

   **Result:** a breakdown of the requirements: the Room and Booking entities, 4 endpoints with response codes, business rules (time validation, booking overlap, UTC date filtering), layer structure, ideas for integration tests, and questions the assignment leaves open.

3. **Goal:** understand the date-based booking filter in detail
   > Filtering by date on read, GET /api/rooms/{roomId}/bookings?date= — explain in more detail.

   **Result:** a step-by-step explanation: how the date becomes a [dayStart, dayEnd) range, the overlap condition, a diagram of edge cases, why UTC is used, and the common mistake of using `StartUtc.Date == date`.

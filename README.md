# ELFBeautyAPI
E.L.F. Beauty API

**A .NET 6 RESTful API to list and search breweries using OpenBreweryDB
 with features including caching, autocomplete, sorting, and API key security.**

**Features**

- List breweries with name, city, and phone number.
- Search across the entire dataset using the dedicated OpenBreweryDB search endpoint.
- Autocomplete suggestions for brewery names.
- Sort by name, city, or distance.
- API versioning (v1) for future upgrades.
- Caching: results cached for 10 minutes to reduce external API calls.
- Middleware:
  Global exception handling
  API key authentication (configurable)
- Swagger UI for interactive testing.
-Configurable external API URLs via appsettings.json.

**Project Structure**

BreweryApi/

├─ Controllers/

│  └─ V1/BreweriesController.cs

├─ Services/BreweryService.cs

├─ Repositories/InMemoryBreweryRepository.cs

├─ Middleware/

│  ├─ ExceptionHandlingMiddleware.cs

│  └─ ApiKeyMiddleware.cs

├─ DTOs/BreweryDto.cs

├─ Configuration/ExternalApiSettings.cs

├─ Infrastructure/DistanceCalculator.cs

├─ Program.cs

├─ appsettings.json

└─ README.md

**Prerequisites**

.NET 6 SDK
Internet connection (for fetching data from OpenBreweryDB)

**Getting Started**
Clone the repository or open the project in Visual Studio / VS Code.
Optionally configure the API key in appsettings.json:
"ApiKey": "YOUR-API-KEY"

**Run the API:**
dotnet run
The API will be available at:
https://localhost:7257

**Testing with Swagger UI**
Open in a browser:
https://localhost:7257/swagger
Click Authorize (top-right) and enter X-API-KEY if configured.

**Test endpoints:**
List breweries
GET /api/v1/breweries?search=Denver&sort=name&page=1&pageSize=25

Autocomplete
GET /api/v1/breweries/autocomplete?q=10&limit=5

**Responses are JSON objects with:**
name, city and phone


**Configuration**
ExternalApis:OpenBrewery → URL for brewery list
ApiKey → optional header for secure endpoints
Logging levels and allowed hosts are configurable via appsettings.json

**Notes**
- Caching improves performance and reduces API calls.
- SOLID architecture ensures maintainable and testable code.

**Easy to extend:**
- Database integration (EF Core + SQLite)
- Authentication/Authorization

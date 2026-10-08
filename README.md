# Restaurant API

REST API for restaurant listings, menus, food, reviews and user accounts. The API is an ASP.NET Core application backed by PostgreSQL.

## Run locally (Windows / PowerShell)

Requirements: .NET 10 SDK and PostgreSQL.

1. Create the `restaurants` database and load the sample dataset. The dump recreates its tables, so only run this against the demo database:

   ```powershell
   createdb -U postgres restaurants
   psql -v ON_ERROR_STOP=1 -U postgres -d restaurants -f "DB dump\db dump.txt"
   ```

   If the database already exists, omit `createdb`. The sample data contains three approved restaurants, one pending restaurant, menus, foods, reviews and demo accounts.

2. Create local API configuration and set the PostgreSQL password in `API\appsettings.json`:

   ```powershell
   Copy-Item API\appsettings.example.json API\appsettings.json
   ```

   The example JWT key and database password are development placeholders; replace them locally. `API\appsettings.json` is ignored by Git.

3. Start the API:

   ```powershell
   dotnet run --project API\RestaurantApi.csproj
   ```

   The launch profile listens on `http://localhost:5298` and opens Swagger UI. Use the seeded admin account `admin@restaurants.local` / `Admin123!`; demo users `anna@example.com`, `john@example.com` and `maria@example.com` use `User123!`.

## API documentation and responses

- Swagger UI: <http://localhost:5298/swagger>
- OpenAPI JSON: <http://localhost:5298/swagger/v1/swagger.json>
- ASP.NET Core OpenAPI JSON: <http://localhost:5298/openapi/v1.json>

OpenAPI lists all 34 controller operations, request/response schemas and documented success/error codes. Responses use JSON (`application/json`); model validation errors use `application/problem+json`.

- Resource create operations return `201 Created` with a `Location` header; account registration returns `201 Created` with its token response.
- Successful updates and reads return `200 OK`.
- Deletes and logout return `204 No Content`.
- Invalid model payloads return `400 Bad Request`; missing or inaccessible resources return `404 Not Found`.
- Authentication/authorization failures return `401` / `403`; duplicate resources return `409 Conflict`.

## Fast API demonstration

Import [`Postman/RestaurantApi.postman_collection.json`](./Postman/RestaurantApi.postman_collection.json) into Postman and run the collection sequentially. It exercises all 34 API operations and checks response status and JSON media types, plus invalid-payload (`400`) and missing-resource (`404`) cases. It creates uniquely named demo resources and removes them at the end.

Set the collection variables `baseUrl`, `adminEmail` and `adminPassword` if your local values differ. For the two image-upload requests, select [`Postman/demo.png`](./Postman/demo.png) as the `file` form-data source if Postman did not retain the file path after import. Run the collection against the sample database and its seeded admin account.

## Git

The root `.gitignore` excludes local configuration, uploads, build output and frontend dependencies. Commit project source, the sample database dump, documentation and the Postman collection; do not commit `API\appsettings.json` or frontend `.env` files.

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

   The launch profile listens on `http://localhost:5298` and opens Swagger UI. Demo logins: `admin@g.com` / `admin` (Admin), `anna@g.com` / `anna` and `john@g.com` / `john` (restaurant owners), `maria@g.com` / `maria` (User). These intentionally simple credentials are for local demos only.

## API documentation and responses

- Swagger UI: <http://localhost:5298/swagger>
- OpenAPI JSON: <http://localhost:5298/swagger/v1/swagger.json>
- ASP.NET Core OpenAPI JSON: <http://localhost:5298/openapi/v1.json>

OpenAPI lists all 27 controller operations, request/response schemas and documented success/error codes. Responses use JSON (`application/json`); model validation errors use `application/problem+json`.

- Domain collection endpoints support `page` (default `1`) and `pageSize` (default `20`, maximum `100`). Restaurant lists also accept `search` and `sort` (`name`, `nameDesc` or `newest`); the existing `status=pending` filter is preserved in pagination links.
- Nested food and review resources use a consistent scope: `/api/restaurants/{restaurantId}/categories/{categoryId}/foods/{foodId}/reviews`. Every supplied parent ID is checked against its child; a mismatched path returns `404`.
- Paginated responses contain `items`, `page`, `pageSize`, `totalItems`, `totalPages` and `_links` (`first`, `prev`, `self`, `next`, `last` where applicable). Restaurant, category, food and review representations also include `_links` to themselves and related resources.
- Resource create operations return `201 Created` with a `Location` header; account registration returns `201 Created` with the created user profile and sets authentication cookies.
- Successful updates and reads return `200 OK`.
- Deletes and logout return `204 No Content`.
- Invalid model payloads return `400 Bad Request`; missing or inaccessible resources return `404 Not Found`.
- Authentication/authorization failures return `401` / `403`; duplicate resources return `409 Conflict`.

## Browser authentication

Login, registration and refresh set the short-lived access JWT and rotating refresh token as `HttpOnly`, `SameSite=Strict` cookies; neither token is returned in JSON or stored in browser `localStorage`. The API reads the access JWT cookie for authorization and retains bearer-header support for non-browser clients.

For CSRF protection, cookie-authenticated clients fetch `GET /api/auth/csrf` and send its `requestToken` in the `X-CSRF-TOKEN` header on every `POST`, `PUT`, `PATCH` and `DELETE` request. The API validates that request token together with its separate `HttpOnly` antiforgery cookie. The frontend automatically handles the token, includes cookies with API requests, and stores only the user profile in local storage. API clients authenticating with an explicit `Authorization: Bearer` header can omit the CSRF token. Cookies use `Secure` outside Development.

## Fast API demonstration

The sample [`DB dump/db dump.txt`](./DB%20dump/db%20dump.txt) contains 5 restaurants, 9 categories, 13 foods and 10 reviews, with meaningful data linked through the hierarchy.

Import [`Postman/RestaurantApi.postman_collection.json`](./Postman/RestaurantApi.postman_collection.json) into Postman and run the collection sequentially with its cookie jar enabled against the sample database. It fetches CSRF tokens, exercises all 27 API operations using authentication cookies, and checks response status and JSON media types, including mismatched-parent and missing-resource (`404`) cases and an invalid-payload (`400`) case. It creates uniquely named demo resources and removes them at the end.

Set the collection variables `baseUrl`, `adminEmail` and `adminPassword` if your local values differ (defaults: `admin@g.com` / `admin`). For the two image-upload requests, select [`Postman/demo.png`](./Postman/demo.png) as the `file` form-data source if Postman did not retain the file path after import. Run the collection against the sample database and its seeded admin account.

## Git

The root `.gitignore` excludes local configuration, uploads, build output and frontend dependencies. Commit project source, the sample database dump, documentation and the Postman collection; do not commit `API\appsettings.json` or frontend `.env` files.

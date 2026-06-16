# Tender Management API (No Google OAuth)

A portfolio-ready ASP.NET Core 9 Web API with email/password authentication, JWT, file uploads, drafts, digital signatures, and full audit trails.

## Setup
1. Generate a JWT secret: `openssl rand -base64 32`
2. Update `appsettings.json` with the secret.
3. Run `dotnet restore && dotnet run`
4. Default users: `admin@tender.com` / `admin123` , `user@example.com` / `user123`
5. Swagger: `https://localhost:5001/swagger`

## Endpoints
- `POST /api/auth/login` – login with email/password
- `POST /api/auth/register` – register new user
- All other endpoints require JWT bearer token.

Enjoy!

# HelionPath

ASP.NET API with a React + Vite frontend.

## Run The Application

Start the backend and frontend together from the repository root:

```powershell
npm --prefix .\HelionPath.Client run dev:all
```

If `npm` is not available globally, use the local Node.js copy from `.tools`:

```powershell
.\.tools\node-v22.16.0-win-x64\npm.cmd --prefix .\HelionPath.Client run dev:all
```

You can also run the same script from the frontend directory:

```powershell
cd HelionPath.Client
npm run dev:all
```

Or, without global `npm`:

```powershell
cd HelionPath.Client
..\.tools\node-v22.16.0-win-x64\npm.cmd run dev:all
```

After startup, the app is available at:

- frontend: `http://localhost:5173`
- Swagger API: `http://localhost:5175/swagger/index.html`

## Run Services Separately

Backend:

```powershell
dotnet run --project HelionPath\HelionPath.csproj --urls http://localhost:5175
```

Frontend:

```powershell
cd HelionPath.Client
npm run dev
```

Without global `npm`:

```powershell
cd HelionPath.Client
..\.tools\node-v22.16.0-win-x64\npm.cmd run dev
```

## Configuration

Create a local environment file for the backend:

```powershell
Copy-Item .\HelionPath\.env.example .\HelionPath\.env
```

Then edit `HelionPath\.env` and fill in your Mammotion API credentials:

```dotenv
MAMMOTION_CLIENT_ID=your-client-id
MAMMOTION_CLIENT_SECRET=your-client-secret
MAMMOTION_GRANT_TYPE=client_credentials
MAMMOTION_TOKEN_ENDPOINT=https://id.mammotion.com/oauth2/token
MAMMOTION_API_BASE=https://api-open.mammotion.com
```

Required values:

- `MAMMOTION_CLIENT_ID`
- `MAMMOTION_CLIENT_SECRET`

Optional values:

- `MAMMOTION_GRANT_TYPE` defaults to `client_credentials`.
- `MAMMOTION_TOKEN_ENDPOINT` and `MAMMOTION_API_BASE` already point to the public Mammotion API endpoints and usually do not need to change.

The `.env` file is ignored by Git. Do not commit real credentials.

The Vite dev server proxies `/api` requests to the backend on `http://localhost:5175`.

## Tests

```powershell
dotnet test HelionPath.slnx
```

## License

This project is licensed under the MIT License. See `LICENSE` for details.

## Project Language

Project documentation, code comments, commit messages, and developer-facing names should be written in English. User-facing UI copy may include multiple languages when it is part of the application feature set.

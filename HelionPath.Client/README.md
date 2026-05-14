# HelionPath Client

React + Vite frontend for the HelionPath ASP.NET API.

## Run locally

Start the backend and frontend together:

```powershell
npm run dev:all
```

If `npm` is not available globally, use the local Node.js copy from the repository:

```powershell
..\.tools\node-v22.16.0-win-x64\npm.cmd run dev:all
```

Or start them separately.

Backend:

```powershell
dotnet run --project ..\HelionPath\HelionPath.csproj --urls http://localhost:5175
```

Frontend:

```powershell
npm run dev
```

Without global `npm`:

```powershell
..\.tools\node-v22.16.0-win-x64\npm.cmd run dev
```

The Vite dev server runs on `http://127.0.0.1:5173` and proxies `/api` to the backend on `http://localhost:5175`.

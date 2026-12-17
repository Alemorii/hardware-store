# MakePC

Aplicación fullstack para armar PCs paso a paso con validación de compatibilidad en tiempo real, catálogo de componentes con especificaciones técnicas y autenticación por usuario.

## Stack tecnológico

- **Backend:** ASP.NET Core Web API (.NET 8), Entity Framework Core 8.0.11, ASP.NET Core Identity + JWT en cookie `httpOnly`, Swagger/OpenAPI.
- **Base de datos:** PostgreSQL (Npgsql).
- **Frontend:** React 19, TypeScript, Vite, React Router, Tailwind CSS v4.

## Estructura del repositorio

```text
hardware-store/
├── backend/
│   ├── MakePc.API/        # Controllers, Program.cs, GlobalExceptionHandler
│   ├── MakePc.Services/   # Lógica de negocio y CompatibilidadService
│   ├── MakePc.Data/       # AppDbContext, repositorios y migraciones EF Core
│   └── MakePc.Entities/   # Modelos (herencia TPT), enums y DTOs
└── frontend/              # Aplicación React + Vite + TypeScript
```

## Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)
- PostgreSQL 16+ (local o en Docker)

## Configuración y ejecución local

### 1. Base de datos (Docker)

```powershell
docker run -d --name makepc-db `
  -e POSTGRES_USER=postgres `
  -e POSTGRES_PASSWORD=postgres `
  -e POSTGRES_DB=makepc `
  -v makepc_pgdata:/var/lib/postgresql/data `
  -p 5432:5432 postgres:17
```

### 2. Backend (`backend/`)

1. Copiá `backend/MakePc.API/appsettings.Example.json` o configurá tu `ConnectionStrings:DefaultConnection` y `Jwt:Key` mediante **User Secrets** (nunca subas claves reales al repositorio):

   ```powershell
   cd backend
   dotnet user-secrets init --project MakePc.API
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=makepc;Username=postgres;Password=postgres" --project MakePc.API
   dotnet user-secrets set "Jwt:Key" "TU_CLAVE_SECRETA_MINIMO_32_CARACTERES" --project MakePc.API
   ```

2. Ejecutá la API (al iniciar aplica las migraciones, siembra categorías, marcas, 24 componentes y el usuario demo automáticamente):

   ```powershell
   dotnet run --project MakePc.API
   ```

   - API: `http://localhost:5177`
   - Swagger: `http://localhost:5177/swagger`

### 3. Frontend (`frontend/`)

1. Creá `frontend/.env.local` tomando como base `frontend/.env.example`:

   ```env
   VITE_API_URL=http://localhost:5177
   ```

2. Instalá dependencias y levantá el servidor de desarrollo:

   ```powershell
   cd frontend
   npm install
   npm run dev
   ```

   - App: `http://localhost:5173`

## Usuario demo

Al iniciar el backend por primera vez se crea automáticamente un usuario de prueba:

- **Email:** `demo@makepc.dev`
- **Contraseña:** `Demo1234`

## Reglas de compatibilidad implementadas

- **CPU ↔ Motherboard:** coincidencia de `Socket` (`AM4`, `AM5`, `LGA1700`, `LGA1851`).
- **Motherboard ↔ RAM:** `TipoMemoria` (`DDR4` / `DDR5`), cantidad total de módulos vs `SlotsRam` y capacidad total vs `MaxRamGb`.
- **Motherboard ↔ Gabinete:** `FactorForma` (`ITX < MicroATX < ATX < EATX`).
- **GPU ↔ Gabinete:** `LongitudMm` vs `MaxLongitudGpuMm`.
- **Almacenamiento ↔ Motherboard:** cantidad de unidades `NVMe` vs `SlotsM2`.
- **Fuente:** potencia vs consumo estimado (`TDP CPU + TDP GPU + 100W`), con error si es insuficiente o advertencia si el margen es menor al 20%.

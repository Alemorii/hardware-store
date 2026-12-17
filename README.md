# MakePC

**MakePC** es una aplicación web para armar tu computadora paso a paso sin preocuparte por incompatibilidades entre piezas. Elegís cada componente en orden —desde el procesador hasta el gabinete— y la plataforma verifica en tiempo real que todo encaje física, técnica y eléctricamente.

- **App en producción:** https://makepc.vercel.app
- **API:** https://makepc.onrender.com

---

## ¿Qué podés hacer en MakePC?

- **Armar tu PC paso a paso:** seguí un recorrido guiado de 7 etapas (*Procesador → Motherboard → Memoria RAM → Placa de Video → Almacenamiento → Fuente → Gabinete*). En cada paso ves únicamente los componentes compatibles con lo que ya elegiste.
- **Validar compatibilidad y consumo en vivo:** conocé al instante el consumo estimado en Watts, el precio total de tu armado y posibles advertencias o conflictos antes de comprar.
- **Explorar el catálogo técnico:** buscá componentes por nombre o modelo, filtrá por categoría y marca, y revisá la ficha técnica detallada de cada producto.
- **Guardar tus armados:** creá una cuenta para administrar múltiples configuraciones y editar o actualizar tus piezas cuando quieras.

### ¿Qué verifica el armador automáticamente?

- **Procesador y Motherboard:** que compartan el mismo zócalo (socket).
- **Motherboard y Memoria RAM:** que coincida el tipo de memoria (`DDR4` / `DDR5`), la cantidad de módulos disponibles y la capacidad máxima soportada.
- **Motherboard y Gabinete:** que el tamaño de la placa (`ITX`, `MicroATX`, `ATX`, `EATX`) entre en el gabinete.
- **Placa de Video y Gabinete:** que el largo de la GPU no supere el espacio máximo del gabinete.
- **Almacenamiento y Motherboard:** que la cantidad de discos NVMe no exceda los slots M.2 disponibles.
- **Fuente de alimentación:** que la potencia cubra el consumo estimado del equipo con margen recomendado.

---

## Probar la aplicación (Cuenta de prueba)

Podés registrarte con tu propio correo o ingresar directamente con la cuenta demo incluida al iniciar el sistema:

- **Email:** `demo@makepc.dev`
- **Contraseña:** `Demo1234`

---

## Instalación y ejecución en local

### Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)
- PostgreSQL 16+ (local o Docker)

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

Configurá la cadena de conexión y la clave JWT usando User Secrets (ver estructura de variables en `backend/MakePc.API/appsettings.Example.json`):

```powershell
cd backend
dotnet user-secrets init --project MakePc.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=makepc;Username=postgres;Password=postgres" --project MakePc.API
dotnet user-secrets set "Jwt:Key" "CAMBIAR_POR_CLAVE_SEGURA_MIN_32_CARACTERES" --project MakePc.API
dotnet run --project MakePc.API
```

Al iniciar por primera vez, la API aplica las migraciones y carga las categorías, marcas, productos iniciales y el usuario demo automáticamente.

- **API:** `http://localhost:5177`
- **Swagger:** `http://localhost:5177/swagger`

### 3. Frontend (`frontend/`)

Creá el archivo `frontend/.env.local` a partir de `frontend/.env.example`:

```env
VITE_API_URL=http://localhost:5177
```

Instalá las dependencias y levantá el servidor de desarrollo:

```powershell
cd frontend
npm install
npm run dev
```

- **Web:** `http://localhost:5173`

---

## Stack y estructura

- **Frontend:** React 19, TypeScript, Vite, React Router, Tailwind CSS v4.
- **Backend:** ASP.NET Core Web API (.NET 8), Entity Framework Core 8, ASP.NET Core Identity + JWT (`httpOnly` cookie).
- **Base de datos:** PostgreSQL (Npgsql).

```text
hardware-store/
├── backend/
│   ├── MakePc.API/        # Controllers, Program.cs, configuración y Dockerfile
│   ├── MakePc.Services/   # Servicios de negocio y motor de compatibilidad
│   ├── MakePc.Data/       # AppDbContext, repositorios y migraciones
│   └── MakePc.Entities/   # Modelos (herencia TPT), enums y DTOs
└── frontend/              # Aplicación React + Vite + TypeScript
```

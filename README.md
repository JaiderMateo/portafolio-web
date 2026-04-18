# Portfolio Web (Full Stack)

Monorepo según especificación técnica: React + Vite + ASP.NET Core 9 + PostgreSQL + Redis, listo para desplegar en **Hetzner + Coolify**.

## Estructura

- `frontend/` — SPA React18, Tailwind 4, Framer Motion, GSAP, React Three Fiber, TanStack Query, Zustand, i18n (es/en), panel admin básico.
- `backend/` — API Minimal .NET 9, MediatR, FluentValidation, EF Core, JWT + refresh en cookie, Redis (caché y rate limit), Hangfire + MailKit para emails de contacto.
- `docker-compose.yml` — entorno local (Postgres, Redis, API, Nginx frontend).

## Requisitos locales

- .NET SDK 9
- Node.js 20+
- Docker (opcional, para compose)
- Herramienta EF (local): desde `backend/`, `dotnet tool restore` y `dotnet tool run dotnet-ef`

## Backend

```bash
cd backend
dotnet tool restore
# Postgres + Redis en marcha (o ajusta appsettings.Development.json)
dotnet ef database update --project src/Portfolio.Infrastructure --startup-project src/Portfolio.API
dotnet run --project src/Portfolio.API
```

Swagger/OpenAPI (desarrollo): `/scalar` (interfaz Scalar). API: `http://localhost:5xxx` (puerto según `launchSettings`).

**Primer usuario admin** (tras migraciones):

```bash
dotnet run --project src/Portfolio.API -- --seed-admin
```

Variables opcionales: `ADMIN_EMAIL`, `ADMIN_PASSWORD` (por defecto `admin@example.com` / `ChangeMe!123`).

## Frontend

```bash
cd frontend
cp .env.example .env
# VITE_API_URL=http://localhost:5XXX  (URL real de la API)
npm install
npm run dev
```

## Docker

```bash
docker compose up --build
```

- Frontend: `http://localhost:3000`
- API: `http://localhost:5000/api/v1/health`

Tras el primer arranque, crea el admin con `docker exec -it <backend_container> dotnet Portfolio.API.dll --seed-admin` (y variables `ADMIN_*` si las usas).

## Producción (Coolify)

1. Desplegar Postgres16 y Redis 7.2.
2. Backend: imagen GHCR, puerto 8080, dominio `api.tudominio.com`, health `/api/v1/health`, variables según `backend/.env.example`.
3. Frontend: imagen GHCR, puerto 80, build args `VITE_API_URL` / `VITE_SITE_URL` apuntando al API y al sitio público.
4. Configurar `Cors__Origins__*` en el backend con el origen del frontend.
5. GitHub Actions: secretos `GHCR_TOKEN`, opcionalmente `COOLIFY_WEBHOOK_FRONTEND` y `COOLIFY_WEBHOOK_BACKEND`.

## Notas

- En este repo, `backend/nuget.config` fuerza **nuget.org** para evitar feeds privados que fallen en CI.
- El panel admin en el frontend muestra el dashboard; el CRUD completo está expuesto en la API (`/api/v1/admin/*`) y puede ampliarse con formularios en la misma base de componentes.
- Ajusta textos del hero, estadísticas “Sobre mí” y enlaces desde `GET/PUT /api/v1/admin/settings` (claves JSON como `about`, `hero`, `social`).

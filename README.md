## Parcial Programación – Angular + API .NET

Estructura:
- `db/schema.sql`: script SQL Server con tablas, claves y seed.
- `backend/`: API mínima .NET 7 con CRUD de TipoDeCorte y Clientes + reporte diario.
- `frontend/`: app Angular standalone con formularios para ambos CRUDs y reporte.

### Backend
1. `cd backend`
2. Ajusta la cadena de conexión en `appsettings.json`.
3. Restaurar y ejecutar:
   - `dotnet restore`
   - `dotnet ef database update` (o ejecuta `db/schema.sql` manualmente).
   - `dotnet run`
4. Swagger en `http://localhost:5000/swagger`.

### Frontend
1. `cd frontend`
2. `npm install`
3. `npm start` y abrir `http://localhost:4200`.

El frontend asume API en `http://localhost:5000` (ajustar en `src/app/services/api.service.ts` si es necesario).

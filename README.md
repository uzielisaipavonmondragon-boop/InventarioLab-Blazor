# Sistema de Inventario de Laboratorio de Computación

Aplicación web hecha con **ASP.NET Core Blazor Server (.NET 8)**, **Bootstrap 5** y **SQL Server**.

## Características
- CRUD completo: Laboratorios, Equipos, Periféricos, Software, Préstamos, Mantenimientos
- Búsqueda en cada listado
- Paginación en todas las tablas
- Reportes en PDF (inventario por laboratorio, préstamos activos, histórico de mantenimientos) usando QuestPDF
- Conexión a **SQL Server local** vía Entity Framework Core
- Diseño con Bootstrap 5 + Bootstrap Icons

## Estructura
```
InventarioLab/        ← Proyecto Blazor (C#)
  Data/               ← DbContext (EF Core)
  Models/             ← Entidades
  Services/           ← Lógica de negocio + reportes
  Pages/              ← Páginas Razor (.razor)
  Shared/             ← Layout y componentes
  wwwroot/            ← CSS estático
Database/
  InventarioLab.sql   ← Script de creación + datos de ejemplo
```

## Cómo ejecutar

### 1. Crear la base de datos
Abre **SQL Server Management Studio** y ejecuta el script:
```
Database/InventarioLab.sql
```
Esto crea la BD `InventarioLab` con tablas y datos de ejemplo.

### 2. Configurar la cadena de conexión
Edita `InventarioLab/appsettings.json` si tu instancia no es `localhost\SQLEXPRESS`:
```json
"ConnectionStrings": {
  "Default": "Server=TU_SERVIDOR;Database=InventarioLab;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 3. Restaurar y ejecutar
Abre el proyecto en **Visual Studio 2022** (o usa CLI):
```bash
cd InventarioLab
dotnet restore
dotnet run
```
Visita `https://localhost:5001`.

## Requisitos
- .NET 8 SDK
- SQL Server (Express o Developer)
- Visual Studio 2022 (recomendado) o VS Code

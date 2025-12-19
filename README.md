# SAF (Sistema de Administración Financiera)

Sistema completo construido con **.NET 10** siguiendo los principios de **Arquitectura Limpia (Clean Architecture)**.

El sistema se compone de dos partes principales:
1.  **SAF.Api**: Backend RESTful seguro y escalable.
2.  **SAF.Web**: Frontend moderno MVC con AdminLTE 4.

## 🚀 Tecnologías

### Backend (SAF.Api)
*   **Framework**: .NET 10
*   **Arquitectura**: Clean Architecture (Api, Application, Domain, Infrastructure, Shared)
*   **Base de Datos**: SQL Server (Entity Framework Core 10)
*   **Autenticación**: JWT (JSON Web Tokens) - Bearer Auth
*   **Mapeo**: Mapster
*   **Documentación**: Swagger / OpenAPI
*   **Logging**: Serilog

### Frontend (SAF.Web)
*   **Framework**: ASP.NET Core MVC (.NET 10)
*   **Plantilla**: [AdminLTE 4](https://github.com/ColorlibHQ/AdminLTE) (Beta)
*   **Diseño**: Bootstrap 5.3 + Bootstrap Icons
*   **Tablas**: DataTables 2.3.5 (Datatables.net) para listados interactivos.
*   **Autenticación**: Cookie Authentication (Consume API JWT).
*   **Assets**: Librerías estáticas (JS/CSS) alojadas localmente en `wwwroot/lib` para independencia de internet.

## ✨ Características Principales

*   **API RESTful**: Endpoints estandarizados y documentados.
*   **Seguridad**: Autenticación doble capa (Cookie en Web -> JWT en API).
*   **Interfaz Moderna**: Dashboard profesional con sidebar, responsive y modo claro/oscuro (AdminLTE).
*   **Gestión de Catálogos**: Visualización avanzada con DataTables (Búsqueda inmediata, paginación, ordenamiento).
*   **Auditoría**: Rastreo automático de creación/modificación de registros.
*   **Arquitectura Modular**: Separación clara de responsabilidades.

## 🛠️ Configuración y Ejecución

### Prerrequisitos
*   .NET 10 SDK
*   SQL Server

### 1. Configuración de Base de Datos
Asegúrate de tener actualizada la cadena de conexión en `SAF.Api/appsettings.json`.

```bash
# Ejecutar migraciones
dotnet ef database update --project SAF.Infrastructure --startup-project SAF.Api
```

### 2. Ejecutar el Backend (API)
La API debe estar corriendo para que la Web funcione.

```bash
cd SAF.Api
dotnet run
```
*   URL API: `http://localhost:5290`
*   Swagger: `http://localhost:5290/swagger`

### 3. Ejecutar el Frontend (Web)
En una nueva terminal:

```bash
cd SAF.Web
dotnet run
```
*   URL Web: `http://localhost:<PUERTO_WEB>`

### 🔑 Credenciales por Defecto
*   **Usuario**: `admin`
*   **Contraseña**: `saf2025`

## 📁 Estructura del Proyecto

*   `SAF.Api`: Controladores y punto de entrada de la API.
*   `SAF.Web`: Interfaz de usuario MVC. Consume la API.
*   `SAF.Application`: Lógica de negocio, servicios, DTOs y mapeos.
*   `SAF.Domain`: Entidades del núcleo y reglas de negocio.
*   `SAF.Infrastructure`: Acceso a datos (EF Core), repositorios y migraciones.
*   `SAF.Shared`: Utilidades comunes.

## 👨‍💻 Desarrollo Frontend

### Librerías Locales
Las librerías de terceros (Bootstrap, AdminLTE, jQuery, DataTables) se encuentran en `SAF.Web/wwwroot/lib`. No se utilizan CDNs externos para asegurar el funcionamiento offline/intranet.

### Agregar una nueva Vista (Consumir API)
1.  **Servicio**: Agrega el método en `ApiService.cs` para llamar al endpoint deseado.
2.  **Controlador**: Crea un Controller en `SAF.Web` (ej. `ClientesController`).
    *   Usa `[Authorize]` para protegerlo.
    *   Llama al `ApiService` para obtener los datos.
3.  **Vista**: Crea la vista Razor (`Index.cshtml`).
    *   Usa el layout `_Layout.cshtml`.
    *   Implementa la tabla HTML con ID único.
    *   En la sección `Scripts`, inicializa el DataTable: `$('#miTabla').DataTable({...})`.

---
Sistema desarrollado siguiendo estándares modernos de .NET.

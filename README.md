# Lab2WebAvAleman

Una aplicación web para gestionar productos y tipos de productos, construida con backend SOA en .NET y frontend en Angular.

## Tecnologías

- **Backend**: .NET 10.0, Entity Framework Core, PostgreSQL
- **Frontend**: Angular

## Estructura del Proyecto

- `ProductoSOA/`: Backend API Web en .NET con modelos de base de datos y servicios
- `ProductoUI/`: Aplicación frontend en Angular

## Primeros Pasos

### Prerrequisitos

- .NET 10.0 SDK
- Node.js y npm
- PostgreSQL (o configurar cadena de conexión)

### Ejecutando el Backend

1. Navegar al directorio del backend:
   ```bash
   cd ProductoSOA
   ```

2. Restaurar dependencias:
   ```bash
   dotnet restore
   ```

3. Ejecutar migraciones de base de datos:
   ```bash
   dotnet ef database update
   ```

4. Iniciar la API:
   ```bash
   dotnet run
   ```

La API estará disponible en `https://localhost:5001` (o verificar launchSettings.json).

### Ejecutando el Frontend

1. Navegar al directorio del frontend:
   ```bash
   cd ProductoUI
   ```

2. Instalar dependencias:
   ```bash
   npm install
   ```

3. Iniciar el servidor de desarrollo:
   ```bash
   ng serve
   ```

La aplicación estará disponible en `http://localhost:4200`.

## Características

- Gestionar productos y tipos de productos
- Backend API RESTful
- Interfaz de usuario Angular responsiva

## Capturas

![alt text](image.png)

![alt text](image-1.png)
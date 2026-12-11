# Sistema de Reservas de Hotel

## Descripción del proyecto

Este proyecto consiste en un sistema web para administrar las reservas de un hotel.

Permite registrar habitaciones, tipos de habitación, servicios, clientes, reservas y pagos. También cuenta con diferentes permisos según el tipo de usuario que ingresa al sistema.

El objetivo es facilitar la administración del hotel y permitir que los clientes puedan realizar y consultar sus reservas.

## Tecnologías utilizadas

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- HTML y CSS
- Bootstrap
- JavaScript

## Funcionalidades principales

### Administrador

El administrador puede:

- Iniciar y cerrar sesión.
- Administrar tipos de habitación.
- Registrar, modificar y eliminar habitaciones.
- Administrar los estados de las reservas.
- Administrar los servicios del hotel.
- Consultar y administrar las reservas.
- Registrar y administrar pagos.
- Consultar reportes de reservas.

### Cliente

El cliente puede:

- Registrarse e iniciar sesión.
- Recuperar su contraseña por correo electrónico.
- Consultar sus reservas.
- Crear nuevas reservas.
- Consultar los detalles de sus reservas.

Cada cliente solamente puede consultar y administrar sus propias reservas.

## Base de datos

El proyecto utiliza SQL Server y Entity Framework Core con el enfoque Code First.

Las tablas se crean y actualizan mediante migraciones.

Entre las principales tablas se encuentran:

- Usuarios y roles.
- Tipos de habitación.
- Habitaciones.
- Estados de reserva.
- Reservas.
- Servicios.
- ReservasServicios.
- Pagos.

## Seguridad

El sistema utiliza ASP.NET Core Identity para administrar los usuarios, contraseñas y permisos.

Existen dos roles:

- **Administrador:** tiene acceso a las funciones de administración.
- **Cliente:** puede gestionar sus propias reservas.

También cuenta con recuperación de contraseña mediante correo electrónico.

## Cómo ejecutar el proyecto

1. Clonar o descargar el repositorio.
2. Abrir la solución en Visual Studio o Visual Studio Code.
3. Configurar la cadena de conexión a SQL Server.
4. Restaurar los paquetes NuGet.
5. Ejecutar las migraciones de Entity Framework Core si es necesario.
6. Iniciar el proyecto.

Para restaurar los paquetes:

```bash
dotnet restore
```

Para aplicar las migraciones:

```bash
dotnet ef database update
```

Para ejecutar el proyecto:

```bash
dotnet run
```

## Configuración

La cadena de conexión a la base de datos debe configurarse mediante la clave `ConexionHotel`.

Los datos de conexión y las credenciales de correo electrónico deben mantenerse privados y no publicarse en GitHub.

## Publicación

El sistema se encuentra publicado en MonsterASP.

**Sitio web:** https://sistemareservashotel.runasp.net/
VISTAS Y FUNCIONALIDADES: https://drive.google.com/drive/folders/1hAZ8aQV-M5riYMATpQQXyUWUYdRvTRZf?usp=sharing

**Repositorio:** https://github.com/cocaroluciag/FinalWebSistemaHotel

## Autora

Proyecto desarrollado como trabajo final de la Tecnicatura Superior en Desarrollo de Software del I.T.E.S. Santa Rosa.

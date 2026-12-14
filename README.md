<<<<<<< HEAD
#  Blazor & .NET

Sistema de administración de personas desarrollado con C#, Blazor y SQL Server, aplicando arquitectura modular e inyección de dependencias.

## Tecnologías utilizadas

- C#
- .NET 10
- Blazor Web App
- Entity Framework Core
- SQL Server
- Docker
- Bootstrap
- Git y GitHub

## Funcionalidades

- Registro de personas.
- Listado de registros.
- Actualización de información.
- Eliminación con confirmación.
- Búsqueda de personas.
- Validación de formularios.
- Persistencia en SQL Server.
- Operaciones asíncronas.

## Arquitectura

```text
Features/
└── Personas/
    ├── Data/
    ├── Interfaces/
    ├── Models/
    ├── Services/
    └── Pages/
```

## Instalación

Se requiere .NET 10, una instancia de SQL Server y la base de datos UTA con la tabla dbo.persona.

Configurar la cadena de conexión DefaultConnection mediante .NET User Secrets.

```bash
dotnet restore
dotnet run
```

Acceder a la ruta `/personas`.

## Autor

Angel Gabriel Bahena Escalante

Proyecto desarrollado con fines de aprendizaje y portafolio profesional.
=======
# Blazor-App
Sistema Escolar desarrollado con Blazor, C#, .NET 10, Entity Framework Core y SQL Server en Docker, utilizando arquitectura modular.
>>>>>>> ee35e73e45bb42e62e3b1fe2bf1e474157a5b5ab

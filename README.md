# Blazor & .NET

Sistema de administración de personas desarrollado con C#, Blazor y SQL Server, aplicando arquitectura modular e inyección de dependencias.

<table>
<tr>
<td valign="top" width="50%">

<h2>🛠️ Tecnologías utilizadas</h2>

<ul>
<li>C#</li>
<li>.NET 10</li>
<li>Blazor Web App</li>
<li>Entity Framework Core</li>
<li>SQL Server</li>
<li>Docker</li>
<li>Bootstrap</li>
<li>Git y GitHub</li>
</ul>

</td>
<td valign="top" width="50%">

<h2>⚙️ Funcionalidades</h2>

<ul>
<li>Registro de personas.</li>
<li>Listado de registros.</li>
<li>Actualización de información.</li>
<li>Eliminación con confirmación.</li>
<li>Búsqueda de personas.</li>
<li>Validación de formularios.</li>
<li>Persistencia en SQL Server.</li>
<li>Operaciones asíncronas.</li>
</ul>

</td>
</tr>
</table>

## 📂 Arquitectura

```text
Features/
└── Personas/
    ├── Data/
    ├── Interfaces/
    ├── Models/
    ├── Services/
    └── Pages/
```

## 🚀 Instalación

Se requiere .NET 10, una instancia de SQL Server y la
base de datos UTA con la tabla dbo.persona.

Configurar la cadena de conexión DefaultConnection
mediante .NET User Secrets.

```bash
dotnet restore
dotnet run
```

Acceder a la ruta `/personas`.

## 👨‍💻 Autor

**Angel Gabriel Bahena Escalante**

Proyecto desarrollado con fines de aprendizaje
y portafolio profesional.

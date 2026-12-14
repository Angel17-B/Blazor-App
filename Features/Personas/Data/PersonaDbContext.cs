using Microsoft.EntityFrameworkCore;
using SistemaEscolar.Features.Personas.Models;

namespace SistemaEscolar.Features.Personas.Data;

// Contexto de conexión con SQL Server.
public class PersonaDbContext : DbContext
{
    // Recibe las opciones de conexión.
    public PersonaDbContext(
        DbContextOptions<PersonaDbContext> options)
        : base(options)
    {
    }

    // Representa la tabla persona.
    public DbSet<Persona> Personas => Set<Persona>();
}
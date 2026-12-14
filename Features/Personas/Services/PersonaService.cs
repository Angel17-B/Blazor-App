using Microsoft.EntityFrameworkCore;
using SistemaEscolar.Features.Personas.Data;
using SistemaEscolar.Features.Personas.Interfaces;
using SistemaEscolar.Features.Personas.Models;

namespace SistemaEscolar.Features.Personas.Services;

public class PersonaService : IPersonaService
{
    // Fábrica para crear contextos de base de datos.
    private readonly IDbContextFactory<PersonaDbContext> _factory;

    // Inyección de dependencias.
    public PersonaService(
        IDbContextFactory<PersonaDbContext> factory)
    {
        _factory = factory;
    }

    // READ: Obtener todas las personas.
    public async Task<List<Persona>> ObtenerTodosAsync()
    {
        await using var db =
            await _factory.CreateDbContextAsync();

        return await db.Personas
            .AsNoTracking()
            .OrderBy(p => p.IdPersona)
            .ToListAsync();
    }

    // READ: Obtener una persona por ID.
    public async Task<Persona?> ObtenerPorIdAsync(int id)
    {
        await using var db =
            await _factory.CreateDbContextAsync();

        return await db.Personas
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPersona == id);
    }

    // CREATE: Registrar persona.
    public async Task CrearAsync(Persona persona)
    {
        await using var db =
            await _factory.CreateDbContextAsync();

        db.Personas.Add(persona);

        await db.SaveChangesAsync();
    }

    // UPDATE: Actualizar persona.
    public async Task<bool> ActualizarAsync(Persona persona)
    {
        await using var db =
            await _factory.CreateDbContextAsync();

        var existente = await db.Personas
            .FindAsync(persona.IdPersona);

        if (existente is null)
            return false;

        // Actualizamos los campos de la persona.
        existente.Nombre = persona.Nombre;
        existente.Paterno = persona.Paterno;
        existente.Materno = persona.Materno;
        existente.Nacimiento = persona.Nacimiento;
        existente.Curp = persona.Curp;
        existente.Genero = persona.Genero;
        existente.Direccion = persona.Direccion;
        existente.Telefono = persona.Telefono;

        await db.SaveChangesAsync();

        return true;
    }

    // DELETE: Eliminar persona.
    public async Task<bool> EliminarAsync(int id)
    {
        await using var db =
            await _factory.CreateDbContextAsync();

        var persona = await db.Personas.FindAsync(id);

        if (persona is null)
            return false;

        db.Personas.Remove(persona);

        await db.SaveChangesAsync();

        return true;
    }
}
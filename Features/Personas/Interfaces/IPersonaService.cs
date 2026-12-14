using SistemaEscolar.Features.Personas.Models;

namespace SistemaEscolar.Features.Personas.Interfaces;

// Contrato de operaciones del módulo Personas.
public interface IPersonaService
{
    // Obtener todas las personas.
    Task<List<Persona>> ObtenerTodosAsync();

    // Obtener una persona por su ID.
    Task<Persona?> ObtenerPorIdAsync(int id);

    // Registrar una persona.
    Task CrearAsync(Persona persona);

    // Actualizar una persona.
    Task<bool> ActualizarAsync(Persona persona);

    // Eliminar una persona.
    Task<bool> EliminarAsync(int id);
}
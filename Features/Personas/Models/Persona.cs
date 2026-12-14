using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaEscolar.Features.Personas.Models;

// Representa la tabla persona del esquema dbo.
[Table("persona", Schema = "dbo")]
public class Persona
{
    // Llave primaria autoincrementable.
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("idPersona")]
    public int IdPersona { get; set; }

    // Nombre de la persona.
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    // Apellido paterno.
    [Required(ErrorMessage = "El apellido paterno es obligatorio")]
    [StringLength(100)]
    [Column("paterno")]
    public string Paterno { get; set; } = string.Empty;

    // Apellido materno opcional.
    [StringLength(100)]
    [Column("materno")]
    public string? Materno { get; set; }

    // Fecha de nacimiento.
    [Required(ErrorMessage = "La fecha es obligatoria")]
    [Column("nacimieto", TypeName = "date")]
    public DateTime? Nacimiento { get; set; }

    // CURP de 18 caracteres.
    [Required(ErrorMessage = "La CURP es obligatoria")]
    [StringLength(18, MinimumLength = 18,
        ErrorMessage = "La CURP debe tener 18 caracteres")]
    [Column("curp")]
    public string Curp { get; set; } = string.Empty;

    // Género de la persona.
    [Required(ErrorMessage = "Selecciona un género")]
    [StringLength(20)]
    [Column("genero")]
    public string Genero { get; set; } = string.Empty;

    // Dirección de domicilio.
    [Required(ErrorMessage = "La dirección es obligatoria")]
    [StringLength(250)]
    [Column("direccion")]
    public string Direccion { get; set; } = string.Empty;

    // Teléfono almacenado como texto.
    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [StringLength(15)]
    [Phone(ErrorMessage = "Teléfono inválido")]
    [Column("telefono")]
    public string Telefono { get; set; } = string.Empty;
}
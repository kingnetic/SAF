namespace SAF.Domain.Common;

public abstract class AuditableEntity
{
    public string UsuarioCreacion { get; set; } = default!;
    public DateTime FechaCreacion { get; set; }
    public string? UsuarioModificacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public bool Activo { get; set; } = true;
}

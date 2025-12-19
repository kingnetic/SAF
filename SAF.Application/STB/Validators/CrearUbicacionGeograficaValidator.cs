using FluentValidation;
using SAF.Application.STB.DTOs;

namespace SAF.Application.STB.Validators;

public class CrearUbicacionGeograficaValidator : AbstractValidator<CrearUbicacionGeograficaDto>
{
    public CrearUbicacionGeograficaValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Codigo).MaximumLength(20);
        RuleFor(x => x.CodigoINEC).MaximumLength(20);
    }
}

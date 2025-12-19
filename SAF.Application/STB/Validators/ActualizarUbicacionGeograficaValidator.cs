using FluentValidation;
using SAF.Application.STB.DTOs;

namespace SAF.Application.STB.Validators;

public class ActualizarUbicacionGeograficaValidator : AbstractValidator<ActualizarUbicacionGeograficaDto>
{
    public ActualizarUbicacionGeograficaValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Codigo).MaximumLength(20);
        RuleFor(x => x.CodigoINEC).MaximumLength(20);
    }
}

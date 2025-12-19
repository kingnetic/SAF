using FluentValidation;
using SAF.Application.STB.DTOs;

namespace SAF.Application.STB.Validators;

public class ActualizarParametroValidator : AbstractValidator<ActualizarParametroDto>
{
    public ActualizarParametroValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ColorValorMin).NotEmpty().MaximumLength(20);
        RuleFor(x => x.ColorValorMax).NotEmpty().MaximumLength(20);
    }
}

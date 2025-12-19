using FluentValidation;
using SAF.Application.STB.DTOs;

namespace SAF.Application.STB.Validators;

public class ActualizarCatalogoValidator : AbstractValidator<ActualizarCatalogoDto>
{
    public ActualizarCatalogoValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Codigo).MaximumLength(20);
        RuleFor(x => x.Descripcion).MaximumLength(300);
    }
}

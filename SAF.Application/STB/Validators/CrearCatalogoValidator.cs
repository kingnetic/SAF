using FluentValidation;
using SAF.Application.STB.DTOs;

public class CrearCatalogoValidator : AbstractValidator<CrearCatalogoDto>
{
    public CrearCatalogoValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Codigo).MaximumLength(20);
        RuleFor(x => x.Descripcion).MaximumLength(300);
    }
}

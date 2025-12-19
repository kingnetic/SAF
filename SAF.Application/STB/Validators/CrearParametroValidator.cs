using FluentValidation;
using SAF.Application.STB.DTOs;

public class CrearParametroValidator : AbstractValidator<CrearParametroDto>
{
    public CrearParametroValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ColorValorMin).NotEmpty().MaximumLength(20);
        RuleFor(x => x.ColorValorMax).NotEmpty().MaximumLength(20);
    }
}

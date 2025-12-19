using FluentValidation;
using SAF.Application.STB.DTOs;

namespace SAF.Application.STB.Validators;

public class ActualizarEstructuraOrganizativaValidator : AbstractValidator<ActualizarEstructuraOrganizativaDto>
{
    public ActualizarEstructuraOrganizativaValidator()
    {
        RuleFor(x => x.Codigo).NotEmpty().MaximumLength(50);
        RuleFor(x => x.NombreLargo).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CentroCosto).MaximumLength(50);
        RuleFor(x => x.NombreCorto).MaximumLength(100);
    }
}

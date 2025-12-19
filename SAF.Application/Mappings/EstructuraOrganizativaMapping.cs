using Mapster;
using SAF.Application.STB.DTOs;
using SAF.Domain.STB;

namespace SAF.Application.Mappings;

public class EstructuraOrganizativaMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CrearEstructuraOrganizativaDto, StbEstructuraOrganizativa>()
            .Ignore(dest => dest.StbEstructuraOrganizativaID)
            .Ignore(dest => dest.UsuarioCreacion)
            .Ignore(dest => dest.FechaCreacion)
            .Ignore(dest => dest.UsuarioModificacion!)
            .Ignore(dest => dest.FechaModificacion!);

        config.NewConfig<ActualizarEstructuraOrganizativaDto, StbEstructuraOrganizativa>()
            .Ignore(dest => dest.StbEstructuraOrganizativaID)
            .Ignore(dest => dest.UsuarioCreacion)
            .Ignore(dest => dest.FechaCreacion)
            .Ignore(dest => dest.UsuarioModificacion!)
            .Ignore(dest => dest.FechaModificacion!);
    }
}

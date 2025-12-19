using Mapster;
using SAF.Application.STB.DTOs;
using SAF.Domain.STB;

namespace SAF.Application.Mappings;

public class ParametroMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CrearParametroDto, StbParametro>()
            .Ignore(dest => dest.StbParametroID)
            .Ignore(dest => dest.UsuarioCreacion)
            .Ignore(dest => dest.FechaCreacion)
            .Ignore(dest => dest.UsuarioModificacion!)
            .Ignore(dest => dest.FechaModificacion!)
            .Ignore(dest => dest.Codigo!);


        config.NewConfig<ActualizarParametroDto, StbParametro>()
            .Ignore(dest => dest.StbParametroID)
            .Ignore(dest => dest.UsuarioCreacion)
            .Ignore(dest => dest.FechaCreacion)
            .Ignore(dest => dest.UsuarioModificacion!)
            .Ignore(dest => dest.FechaModificacion!);

    }
}

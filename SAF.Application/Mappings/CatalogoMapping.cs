using Mapster;
using SAF.Application.STB.DTOs;
using SAF.Domain.STB;

namespace SAF.Application.Mappings;

public class CatalogoMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CrearCatalogoDto, StbCatalogo>()
            .Ignore(dest => dest.StbCatalogoID)
            .Ignore(dest => dest.UsuarioCreacion)
            .Ignore(dest => dest.FechaCreacion)
            .Ignore(dest => dest.UsuarioModificacion!)
            .Ignore(dest => dest.FechaModificacion!);


        config.NewConfig<ActualizarCatalogoDto, StbCatalogo>()
            .Ignore(dest => dest.StbCatalogoID)
            .Ignore(dest => dest.UsuarioCreacion)
            .Ignore(dest => dest.FechaCreacion)
            .Ignore(dest => dest.UsuarioModificacion!)
            .Ignore(dest => dest.FechaModificacion!);

    }
}

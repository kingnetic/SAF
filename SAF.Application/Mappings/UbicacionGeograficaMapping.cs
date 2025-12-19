using Mapster;
using SAF.Application.STB.DTOs;
using SAF.Domain.STB;

namespace SAF.Application.Mappings;

public class UbicacionGeograficaMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CrearUbicacionGeograficaDto, StbUbicacionGeografica>()
            .Ignore(dest => dest.StbUbicacionGeograficaID)
            .Ignore(dest => dest.UsuarioCreacion)
            .Ignore(dest => dest.FechaCreacion)
            .Ignore(dest => dest.UsuarioModificacion!)
            .Ignore(dest => dest.FechaModificacion!);

        config.NewConfig<ActualizarUbicacionGeograficaDto, StbUbicacionGeografica>()
            .Ignore(dest => dest.StbUbicacionGeograficaID)
            .Ignore(dest => dest.UsuarioCreacion)
            .Ignore(dest => dest.FechaCreacion)
            .Ignore(dest => dest.UsuarioModificacion!)
            .Ignore(dest => dest.FechaModificacion!);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAF.Application.STB;
using SAF.Application.STB.DTOs;

namespace SAF.Api.Controllers;

/// <summary>
/// Controlador para la gestión de catálogos del sistema SAF.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class CatalogosController(CatalogoService service) : ControllerBase
{
    /// <summary>
    /// Obtiene una lista paginada de catálogos.
    /// </summary>
    /// <param name="page">Número de página (por defecto 1).</param>
    /// <param name="pageSize">Tamaño de página (por defecto 10).</param>
    /// <param name="activo">Filtrar solo registros activos (opcional).</param>
    /// <returns>Lista paginada de catálogos.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] bool? activo = null)
    {
        var result = await service.GetPagedAsync(page, pageSize, activo);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene un catálogo específico por su ID.
    /// </summary>
    /// <param name="id">ID del catálogo.</param>
    /// <returns>Detalle del catálogo.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CatalogoDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await service.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
    }

    /// <summary>
    /// Crea un nuevo catálogo.
    /// </summary>
    /// <param name="dto">Datos del catálogo.</param>
    /// <returns>Resultado de la creación.</returns>
    [HttpPost]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CrearCatalogoDto dto)
    {
        var result = await service.CrearAsync(dto);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    /// <summary>
    /// Actualiza un catálogo existente.
    /// </summary>
    /// <param name="id">ID del catálogo a actualizar.</param>
    /// <param name="dto">Datos actualizados.</param>
    /// <returns>Resultado de la actualización.</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] ActualizarCatalogoDto dto)
    {
        var result = await service.ActualizarAsync(id, dto);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    /// <summary>
    /// Elimina físicamente un catálogo de la base de datos.
    /// </summary>
    /// <param name="id">ID del catálogo a eliminar.</param>
    /// <returns>Resultado de la eliminación.</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await service.EliminarAsync(id);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }
}

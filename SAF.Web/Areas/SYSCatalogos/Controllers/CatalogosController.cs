using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAF.Application.Common;
using SAF.Application.STB.DTOs;
using SAF.Web.Services;

namespace SAF.Web.Areas.SYSCatalogos.Controllers;

[Area("SYSCatalogos")]
[Authorize]
public class CatalogosController(ApiService apiService) : Controller
{
    public async Task<IActionResult> Index()
    {
        // Example: Fetch generic data or specifically catalogs
        var response = await apiService.GetAsync<PagedResult<CatalogoDto>>("Catalogos");
        return View(response?.Value ?? new List<CatalogoDto>());
    }
}

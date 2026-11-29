using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PymeCafe.Models;

namespace PymeCafe.Controllers;

[ApiController]
[Route("api/Producto")]
public class ProductoAPIController : ControllerBase
{
    private readonly MyContext _db;
    public ProductoAPIController(MyContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await _db.Productos
            .OrderByDescending(x => x.ProductoId)
            .Select(x => new {
                id = x.ProductoId,
                nombre = x.NombreProducto,
                precio = x.Precio,
                descripcion = x.Descripcion
            })
            .Take(12)
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _db.Productos
            .Where(x => x.ProductoId == id)
            .Select(x => new {
                id = x.ProductoId,
                nombre = x.NombreProducto,
                precio = x.Precio,
                descripcion = x.Descripcion
            })
            .FirstOrDefaultAsync();
        if (p == null) return NotFound();
        return Ok(p);
    }
}

using Microsoft.AspNetCore.Mvc;
using pedidos.Data;
using pedidos.Models;
using Microsoft.EntityFrameworkCore;

namespace pedidos.Controllers;

[ApiController]
[Route("api/pedidos")]
public class PedidosController : ControllerBase
{
    private readonly PedidosDbContext _context;

    public PedidosController(PedidosDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IEnumerable<Pedido>> Get()
        => await _context.Pedidos.ToListAsync();

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Pedido pedido)
    {
        _context.Pedidos.Add(pedido);
	await _context.SaveChangesAsync();

	await _context.Entry(pedido).ReloadAsync();

	return Ok(pedido);
    }
}

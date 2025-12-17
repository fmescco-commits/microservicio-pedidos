using Microsoft.EntityFrameworkCore;
using pedidos.Models;

namespace pedidos.Data;

public class PedidosDbContext : DbContext
{
    public PedidosDbContext(DbContextOptions<PedidosDbContext> options) : base(options) { }

    public DbSet<Pedido> Pedidos => Set<Pedido>();
}

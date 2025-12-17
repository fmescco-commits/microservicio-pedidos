namespace pedidos.Models;

public class Pedido
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int ProductoId { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
}


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica2Unidad3Ventas.Data;
using Practica2Unidad3Ventas.ViewModels;

namespace Practica2Unidad3Ventas.Componentes
{
    public class ProductosViewComponent : ViewComponent
    {
        private readonly Practica2U3VentasContext _context;

        public ProductosViewComponent(Practica2U3VentasContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var fechaInicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            var topProductos = await _context.DetalleVenta // DbSet<DetalleVentum>
                .Include(d => d.IdventaNavigation) // Incluye la Venta para filtrar por fecha
                .Where(d => d.IdventaNavigation.FechaHora >= fechaInicioMes) // ASUMO: Venta tiene propiedad 'Fecha'
                .GroupBy(d => d.Idarticulo)
                .Select(g => new ProductoViewModel
                {
                    // Usa la navegación 'IdarticuloNavigation' para obtener el nombre del Articulo
                    NombreProducto = g.First().IdarticuloNavigation.Nombre, // ASUMO: Articulo tiene propiedad 'Nombre'
                    CantidadVendida = g.Sum(d => d.Cantidad) // ASUMO: DetalleVentum tiene propiedad 'Cantidad'
                })
                .OrderByDescending(r => r.CantidadVendida)
                .Take(10)
                .ToListAsync();

            return View(topProductos);
        }
    }
}
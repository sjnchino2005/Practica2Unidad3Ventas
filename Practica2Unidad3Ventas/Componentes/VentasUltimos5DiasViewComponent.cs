using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica2Unidad3Ventas.Data;
using Practica2Unidad3Ventas.ViewModels;

namespace Practica2Unidad3Ventas.Componentes
{
    public class VentasUltimos5DiasViewComponent : ViewComponent
    {
        private readonly Practica2U3VentasContext _context;

        public VentasUltimos5DiasViewComponent(Practica2U3VentasContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var haceCincoDias = DateTime.Now.AddDays(-5).Date; // Solo la fecha, sin hora

            var ventas = await _context.Venta // DbSet<Ventum>
                .Where(v => v.FechaHora >= haceCincoDias) // ASUMO: la propiedad de fecha es 'Fecha' o 'FechaVenta'
                .OrderByDescending(v => v.FechaHora)
                .Select(v => new VentaRecienteViewModel
                {
                    VentaId = v.Idventa,
                    FechaVenta = v.FechaHora, // ASUMO: la propiedad de fecha es 'Fecha'
                    TotalVenta = v.Total, // ASUMO: la propiedad del total es 'Total'
                    NombreCliente = v.IdclienteNavigation.Nombre // ASUMO: Persona tiene una propiedad 'Nombre'
                })
                .ToListAsync();

            return View(ventas);
        }
    }
}
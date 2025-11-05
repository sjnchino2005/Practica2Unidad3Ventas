using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica2Unidad3Ventas.Data;
using Practica2Unidad3Ventas.ViewModels;

namespace Practica2Unidad3Ventas.Componentes
{
    public class VendedoresViewComponent : ViewComponent
    {
        private readonly Practica2U3VentasContext _context;

        public VendedoresViewComponent(Practica2U3VentasContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var fechaInicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            var topVendedores = await _context.Venta // DbSet<Ventum>
                .Where(v => v.FechaHora >= fechaInicioMes) // ASUMO: la propiedad de fecha es 'Fecha' o 'FechaVenta'
                .GroupBy(v => v.Idusuario) // ASUMO: la propiedad del vendedor es 'IdUsuario' (string)
                .Select(g => new VendedorViewModel
                {
                    NombreUsuario = _context.Users
                                        .Where(u => u.Id == g.Key)
                                        .Select(u => u.UserName) // Usamos el UserName del IdentityUser
                                        .FirstOrDefault() ?? "Usuario Desconocido",
                    CantidadVentas = g.Count(),
                    TotalVendido = g.Sum(v => v.Total) // ASUMO: la propiedad del total es 'Total' o 'TotalVenta'
                })
                .OrderByDescending(r => r.CantidadVentas)
                .Take(5)
                .ToListAsync();

            return View(topVendedores);
        }
    }
}
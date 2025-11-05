using Microsoft.AspNetCore.Mvc;
using Practica2Unidad3Ventas.Data;
using Practica2Unidad3Ventas.ViewModels;

namespace Practica2Unidad3Ventas.Componentes
{
    public class ReporteVentasUltimos10 : ViewComponent
    {
        private readonly Practica2U3VentasContext _context;

        public ReporteVentasUltimos10(Practica2U3VentasContext context)
        {
            this._context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var UltimasVentas = _context.Venta.Where(v => v.FechaHora >= DateTime.Today)
            .OrderByDescending(v => v.FechaHora).Take(10).ToList();
            ///crear mapeo para ventas ultimos 10
            List<ReporteVentasUltimos10ViewModel> reportViewModel = new List<ReporteVentasUltimos10ViewModel>();
            foreach (var item in UltimasVentas)
            {
                var itemViewModel = new ReporteVentasUltimos10ViewModel();
                itemViewModel.FechaHora = item.FechaHora;
                itemViewModel.Total = item.Total;

                reportViewModel.Add(itemViewModel);
            }
            return View(reportViewModel);
        }
    }
}

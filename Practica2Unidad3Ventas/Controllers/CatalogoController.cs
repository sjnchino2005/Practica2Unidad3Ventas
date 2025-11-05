using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica2Unidad3Ventas.Data;
using Practica2Unidad3Ventas.Models;
using Practica2Unidad3Ventas.ViewModels;

namespace Practica2Unidad3Ventas.Controllers

{

    
    public class CatalogoController : Controller
    {
        private readonly Practica2U3VentasContext _context;
        private readonly IMapper _mapper;

        public CatalogoController(Practica2U3VentasContext context , IMapper mapper) 
        {
            this._context = context;
            this._mapper = mapper;
        }
        // GET: CatalogoController
        public ActionResult Index(int? Id)
        {
            return View(Id);
        }

        // GET: CatalogoController/Details/5
        public ActionResult Details(int ArticuloID)
        {
            var articulo=  _context.Articulos.Include(a => a.IdcategoriaNavigation)
                .Where(a => a.Idarticulo == ArticuloID).FirstOrDefault();

            ArticuloViewModels viewModel= null;

            if (articulo != null)
            {
              viewModel = _mapper.Map<ArticuloViewModels>(articulo);
            }
            return View(viewModel);
        }
        [HttpPost]
        public ActionResult Details(int ArticuloID, int? Cantidad)
        {
            var articulo = _context.Articulos
                .Where(a => a.Idarticulo == ArticuloID).FirstOrDefault();

            if (articulo == null)
            {
                return NotFound();
            }

            if (!Cantidad.HasValue || Cantidad.Value <= 0)
            {
                ViewData["Mensaje"] = "Ingrese una cantidad válida.";
                var vmInvalid = _mapper.Map<ArticuloViewModels>(articulo);
                return View(vmInvalid);
            }

            if (articulo.Stock == 0)
            {
                return BadRequest("No hay stock disponible");
            }
            if (articulo.Stock < Cantidad)
            {
                return BadRequest("No hay stock suficiente");
            }

            // Crear venta y detalle, rellenando campos obligatorios
            var venta = new Ventum();
            venta.Total = Cantidad.Value * articulo.PrecioVenta;
            venta.FechaHora = DateTime.Now;
            venta.Idcliente = 1;
            venta.Idusuario =  User.Identity.Name;
            venta.Impuesto = 5;
            venta.NumComprobante = "_";
            venta.TipoComprobante = "_";

            venta.Estado = "PAGADO";

            DetalleVentum detalleVenta = new DetalleVentum();
            detalleVenta.Cantidad = Cantidad.Value;
            detalleVenta.Idarticulo = ArticuloID;
            detalleVenta.Precio = articulo.PrecioVenta;

            venta.DetalleVenta.Add(detalleVenta);

            try
            {
                _context.Venta.Add(venta);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                return BadRequest("Error al procesar la venta" + ex.Message);
            }
            articulo.Stock -= articulo.Stock - Cantidad.Value;

            try
            {
                _context.Update(articulo);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {

            }
            ViewData["Mensaje"] = "Producto agregado al carrito";
            var viewModel = _mapper.Map<ArticuloViewModels>(articulo);
            return View(viewModel);
        }

    }
}

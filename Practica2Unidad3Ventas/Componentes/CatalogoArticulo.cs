using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica2Unidad3Ventas.Data;
using Practica2Unidad3Ventas.ViewModels;

namespace Practica2Unidad3Ventas.Componentes
{
    public class CatalogoArticulo : ViewComponent
    {
        private readonly Practica2U3VentasContext _context;
        private readonly IMapper _mapper;

        public CatalogoArticulo(Practica2U3VentasContext context, IMapper mapper)
        {
            this._context = context;
            this._mapper = mapper;
        }
        public async Task<IViewComponentResult> InvokeAsync(int? categoriaId)
        {
          var viewModelArticulos = new List<ArticuloViewModels>();
            if (categoriaId != null) 
            {
                var articulosDB = await _context.Articulos.Where(a => a.Idcategoria == categoriaId).ToListAsync();
                viewModelArticulos = _mapper.Map<List<ArticuloViewModels>>(articulosDB);
            }

            return View(viewModelArticulos);
        }
    }
}

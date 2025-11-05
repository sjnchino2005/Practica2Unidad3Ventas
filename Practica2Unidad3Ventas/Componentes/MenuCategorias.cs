using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica2Unidad3Ventas.Data;
using Practica2Unidad3Ventas.ViewModels;

namespace Practica2Unidad3Ventas.Componentes
{
    public class MenuCategorias : ViewComponent
    {
        private readonly Practica2U3VentasContext _context;
        private readonly IMapper _mapper;

        public MenuCategorias(Practica2U3VentasContext context , IMapper mapper) 
        {
            this._context = context;
            this._mapper = mapper;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // llamar a la base de datos para obtener las categorias
            var categoriasDB = await _context.Categoria.ToListAsync();
            var ViewModelList = _mapper.Map<List<CategoriaViewModels>>(categoriasDB);
           
            return View(ViewModelList);
        }
    }
}

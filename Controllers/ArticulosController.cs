using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Practica2Unidad3Ventas.Data;
using Practica2Unidad3Ventas.Models;
using Practica2Unidad3Ventas.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Practica2Unidad3Ventas.Controllers

{

    public class ArticulosController : Controller

    {

        private readonly Practica2U3VentasContext _context;

        private readonly IMapper _mapper;

        public ArticulosController(Practica2U3VentasContext context,

            IMapper mapper)

        {

            _context = context;

            this._mapper = mapper;

        }

        // GET: Articulos

        public async Task<IActionResult> Index()

        {

            var articulosDesdeDB = await _context.Articulos.Include(a => a.IdcategoriaNavigation).ToListAsync();

            var articulosViewModels = _mapper.Map<List<ViewModels.ArticuloViewModels>>(articulosDesdeDB);

            return View(articulosViewModels);

        }

        // GET: Articulos/Details/5

        public async Task<IActionResult> Details(int? id)

        {

            if (id == null)

            {

                return NotFound();

            }

            var articuloDesdeDB = await _context.Articulos

                .Include(a => a.IdcategoriaNavigation)

                .FirstOrDefaultAsync(m => m.Idarticulo == id);

            if (articuloDesdeDB == null)

            {

                return NotFound();

            }

            //Mapeo de la categoria encontrada

            var ViewModel = _mapper.Map<ViewModels.ArticuloViewModels>(articuloDesdeDB);

            return View(ViewModel);

        }

        // GET: Articulos/Create

        public IActionResult Create()

        {

            ViewData["Idcategoria"] = new SelectList(_context.Categoria, "Idcategoria", "Idcategoria");

            return View();

        }

        // POST: Articulos/Create

        // To protect from overposting attacks, enable the specific properties you want to bind to.

        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create([Bind("Idarticulo,Idcategoria,Codigo,Nombre,PrecioVenta,Stock,Descripcion,Estado")] ArticuloViewModels articuloViewModels)

        {

            if (ModelState.IsValid)

            {

                //mapear desde el viewmodel a la entidad

                var ArticuloDB = _mapper.Map<Articulo>(articuloViewModels);

                _context.Add(ArticuloDB);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));

            }

            ViewData["Idcategoria"] = new SelectList(_context.Categoria, "Idcategoria", "Idcategoria", articuloViewModels.Idcategoria);

            return View(articuloViewModels);

        }

        // GET: Articulos/Edit/5

        public async Task<IActionResult> Edit(int? id)

        {

            if (id == null)

            {

                return NotFound();

            }

            var articuloDB = await _context.Articulos.FindAsync(id);

            if (articuloDB == null)

            {

                return NotFound();

            }

            var ArticuloViewModel = _mapper.Map<ArticuloViewModels>(articuloDB);

            ViewData["Idcategoria"] = new SelectList(_context.Categoria, "Idcategoria", "Idcategoria", ArticuloViewModel.Idcategoria);

            return View(ArticuloViewModel);

        }

        // POST: Articulos/Edit/5

        // To protect from overposting attacks, enable the specific properties you want to bind to.

        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(int id, [Bind("Idarticulo,Idcategoria,Codigo,Nombre,PrecioVenta,Stock,Descripcion,Estado")] ArticuloViewModels articuloViewModels)

        {

            if (id != articuloViewModels.Idarticulo)

            {

                return NotFound();

            }

            if (ModelState.IsValid)

            {

                try

                {

                    var articuloDB = await _context.Articulos.FindAsync(id);

                    if (articuloDB == null)

                    {

                        return NotFound();

                    }

                    _mapper.Map<ArticuloViewModels, Articulo>(articuloViewModels, articuloDB);

                    _context.Update(articuloDB);

                    await _context.SaveChangesAsync();

                }

                catch (DbUpdateConcurrencyException)

                {

                    if (!ArticuloExists(articuloViewModels.Idarticulo))

                    {

                        return NotFound();

                    }

                    else

                    {

                        throw;

                    }

                }

                return RedirectToAction(nameof(Index));

            }


            ViewData["Idcategoria"] = new SelectList(_context.Categoria, "Idcategoria", "Idcategoria", articuloViewModels.Idcategoria);

            return View(articuloViewModels);

        }

        // GET: Articulos/Delete/5

        public async Task<IActionResult> Delete(int? id)

        {

            if (id == null)

            {

                return NotFound();

            }

            var articulo = await _context.Articulos

                .Include(a => a.IdcategoriaNavigation)

                .FirstOrDefaultAsync(m => m.Idarticulo == id);

            if (articulo == null)

            {

                return NotFound();

            }

            var ViewModel = _mapper.Map<ViewModels.ArticuloViewModels>(articulo);

            return View(ViewModel);

        }

        // POST: Articulos/Delete/5

        [HttpPost, ActionName("Delete")]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteConfirmed(int id)

        {

            var articulo = await _context.Articulos.FindAsync(id);

            if (articulo != null)

            {

                _context.Articulos.Remove(articulo);

            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }

        private bool ArticuloExists(int id)

        {

            return _context.Articulos.Any(e => e.Idarticulo == id);

        }

    }

}







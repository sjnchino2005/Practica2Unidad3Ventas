using AutoMapper;
using Microsoft.AspNetCore.Authorization;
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
    [Authorize(Roles = "Adminastrador")]
    public class CategoriasController : Controller
    {
        private readonly Practica2U3VentasContext _context;
        private readonly IMapper _mapper;

        public CategoriasController(Practica2U3VentasContext context,
            IMapper mapper)
        {
            _context = context;
            this._mapper = mapper;
        }

        // GET: Categorias
        public async Task<IActionResult> Index()
        {
            var categoriasDesdeDB = await _context.Categoria.ToListAsync();
            var categoriasViewModel = _mapper.Map<List<CategoriaViewModels>>(categoriasDesdeDB);
            return View(categoriasViewModel);
        }

        // GET: Categorias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoriasDesdeDB = await _context.Categoria
                .FirstOrDefaultAsync(m => m.Idcategoria == id);
            if (categoriasDesdeDB == null)
            {
                return NotFound();
            }
            //Mapeo de la categoria encontrada
            var categoriasViewModel = _mapper.Map<CategoriaViewModels>(categoriasDesdeDB);
            return View(categoriasViewModel);
        }

        // GET: Categorias/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categorias/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Idcategoria,Nombre,Descripcion,Estado")] CategoriaViewModels categoriaViewModels)
        {
            if (ModelState.IsValid)
            {
                //mapear desde el viewmodel a la entidad
                var categorium = _mapper.Map<Categorium>(categoriaViewModels);
                _context.Add(categorium);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(categoriaViewModels);
        }

        // GET: Categorias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoria = await _context.Categoria.FindAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            var categoriaViewModel = _mapper.Map<CategoriaViewModels>(categoria);
            return View(categoriaViewModel);
        }

        // POST: Categorias/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Idcategoria,Nombre,Descripcion,Estado")] CategoriaViewModels categoriaViewModels)
        {
            if (id != categoriaViewModels.Idcategoria)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var categorium = await _context.Categoria.FindAsync(id);
                    if (categorium == null) 
                    {
                        return NotFound();
                    }
                    //Mapear los cambios desde el ViewModel a modelo de entidad
                    _mapper.Map<CategoriaViewModels, Categorium>(categoriaViewModels,categorium);

                    _context.Update(categorium);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoriumExists(categoriaViewModels.Idcategoria))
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
            return View(categoriaViewModels);
        }

        // GET: Categorias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoriasDesdeDB = await _context.Categoria
                .FirstOrDefaultAsync(m => m.Idcategoria == id);
            if (categoriasDesdeDB == null)
            {
                return NotFound();
            }
            var categoriasViewModel = _mapper.Map<CategoriaViewModels>(categoriasDesdeDB);
            return View(categoriasViewModel);
        }

        // POST: Categorias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categorium = await _context.Categoria.FindAsync(id);
            if (categorium != null)
            {
                _context.Categoria.Remove(categorium);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CategoriumExists(int id)
        {
            return _context.Categoria.Any(e => e.Idcategoria == id);
        }
        // Reemplazar el constructor incorrecto por uno válido y asignar correctamente los campos privados

  
    }
}

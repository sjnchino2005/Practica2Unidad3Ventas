using Microsoft.EntityFrameworkCore;
using Practica2Unidad3Ventas.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica2Unidad3Ventas.ViewModels
{
    public class ArticuloViewModels
    {
    
        public int Idarticulo { get; set; }
        public string? NombreCategoria { get; set; }
        public int Idcategoria { get; set; }
    
        [StringLength(50)]
        public string? Codigo { get; set; }

        public string Nombre { get; set; } = null!;
        public decimal PrecioVenta { get; set; }

        public int Stock { get; set; }

        [StringLength(256)]
        public string? Descripcion { get; set; }
        public bool? Estado { get; set; }

    }
}

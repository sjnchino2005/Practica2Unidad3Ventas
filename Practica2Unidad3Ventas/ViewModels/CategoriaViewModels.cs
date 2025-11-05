using Microsoft.EntityFrameworkCore;
using Practica2Unidad3Ventas.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica2Unidad3Ventas.ViewModels
{
    public class CategoriaViewModels
    {
        public int Idcategoria { get; set; } 
        [StringLength(50)]    
        public string Nombre { get; set; }
     
        [StringLength(256)]    
        public string? Descripcion { get; set; }
        public bool? Estado { get; set; }
 
    }
}

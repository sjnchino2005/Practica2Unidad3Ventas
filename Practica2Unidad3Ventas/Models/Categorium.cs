using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Practica2Unidad3Ventas.Models;

[Table("categoria")]
[Index("Nombre", Name = "UQ__categori__72AFBCC66CA9B3D6", IsUnique = true)]
public partial class Categorium
{
    [Key]
    [Column("idcategoria")]
    public int Idcategoria { get; set; }

    [Column("nombre")]
    [StringLength(50)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [Column("descripcion")]
    [StringLength(256)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [Column("estado")]
    public bool? Estado { get; set; }

    [InverseProperty("IdcategoriaNavigation")]
    public virtual ICollection<Articulo> Articulos { get; set; } = new List<Articulo>();
}

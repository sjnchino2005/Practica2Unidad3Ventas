using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Practica2Unidad3Ventas.Models;

[Table("articulo")]
[Index("Nombre", Name = "UQ__articulo__72AFBCC63AB12F2D", IsUnique = true)]
public partial class Articulo
{
    [Key]
    [Column("idarticulo")]
    public int Idarticulo { get; set; }

    [Column("idcategoria")]
    public int Idcategoria { get; set; }

    [Column("codigo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Codigo { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [Column("precio_venta", TypeName = "decimal(11, 2)")]
    public decimal PrecioVenta { get; set; }

    [Column("stock")]
    public int Stock { get; set; }

    [Column("descripcion")]
    [StringLength(256)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [Column("estado")]
    public bool? Estado { get; set; }

    [InverseProperty("IdarticuloNavigation")]
    public virtual ICollection<DetalleIngreso> DetalleIngresos { get; set; } = new List<DetalleIngreso>();

    [InverseProperty("IdarticuloNavigation")]
    public virtual ICollection<DetalleVentum> DetalleVenta { get; set; } = new List<DetalleVentum>();

    [ForeignKey("Idcategoria")]
    [InverseProperty("Articulos")]
    public virtual Categorium IdcategoriaNavigation { get; set; } = null!;
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Practica2Unidad3Ventas.Models;

[Table("detalle_venta")]
public partial class DetalleVentum
{
    [Key]
    [Column("iddetalle_venta")]
    public int IddetalleVenta { get; set; }

    [Column("idventa")]
    public int Idventa { get; set; }

    [Column("idarticulo")]
    public int Idarticulo { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("precio", TypeName = "decimal(11, 2)")]
    public decimal Precio { get; set; }

    [Column("descuento", TypeName = "decimal(11, 2)")]
    public decimal Descuento { get; set; }

    [ForeignKey("Idarticulo")]
    [InverseProperty("DetalleVenta")]
    public virtual Articulo IdarticuloNavigation { get; set; } = null!;

    [ForeignKey("Idventa")]
    [InverseProperty("DetalleVenta")]
    public virtual Ventum IdventaNavigation { get; set; } = null!;
}

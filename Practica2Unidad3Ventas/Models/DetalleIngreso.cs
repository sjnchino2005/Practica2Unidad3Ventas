using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Practica2Unidad3Ventas.Models;

[Table("detalle_ingreso")]
public partial class DetalleIngreso
{
    [Key]
    [Column("iddetalle_ingreso")]
    public int IddetalleIngreso { get; set; }

    [Column("idingreso")]
    public int Idingreso { get; set; }

    [Column("idarticulo")]
    public int Idarticulo { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("precio", TypeName = "decimal(11, 2)")]
    public decimal Precio { get; set; }

    [ForeignKey("Idarticulo")]
    [InverseProperty("DetalleIngresos")]
    public virtual Articulo IdarticuloNavigation { get; set; } = null!;

    [ForeignKey("Idingreso")]
    [InverseProperty("DetalleIngresos")]
    public virtual Ingreso IdingresoNavigation { get; set; } = null!;
}

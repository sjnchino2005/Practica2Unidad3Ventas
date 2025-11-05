using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Practica2Unidad3Ventas.Models;

[Table("venta")]
public partial class Ventum
{
    [Key]
    [Column("idventa")]
    public int Idventa { get; set; }

    [Column("idcliente")]
    public int Idcliente { get; set; }

    [Column("idusuario")]
    [StringLength(450)]
    public string Idusuario { get; set; } = null!;

    [Column("tipo_comprobante")]
    [StringLength(20)]
    [Unicode(false)]
    public string TipoComprobante { get; set; } = null!;

    [Column("serie_comprobante")]
    [StringLength(7)]
    [Unicode(false)]
    public string? SerieComprobante { get; set; }

    [Column("num_comprobante")]
    [StringLength(10)]
    [Unicode(false)]
    public string NumComprobante { get; set; } = null!;

    [Column("fecha_hora", TypeName = "datetime")]
    public DateTime FechaHora { get; set; }

    [Column("impuesto", TypeName = "decimal(4, 2)")]
    public decimal Impuesto { get; set; }

    [Column("total", TypeName = "decimal(11, 2)")]
    public decimal Total { get; set; }

    [Column("estado")]
    [StringLength(20)]
    [Unicode(false)]
    public string Estado { get; set; } = null!;

    [InverseProperty("IdventaNavigation")]
    public virtual ICollection<DetalleVentum> DetalleVenta { get; set; } = new List<DetalleVentum>();

    [ForeignKey("Idcliente")]
    [InverseProperty("Venta")]
    public virtual Persona IdclienteNavigation { get; set; } = null!;
}

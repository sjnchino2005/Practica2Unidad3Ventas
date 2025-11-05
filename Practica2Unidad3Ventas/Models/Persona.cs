using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Practica2Unidad3Ventas.Models;

[Table("persona")]
public partial class Persona
{
    [Key]
    [Column("idpersona")]
    public int Idpersona { get; set; }

    [Column("tipo_persona")]
    [StringLength(20)]
    [Unicode(false)]
    public string TipoPersona { get; set; } = null!;

    [Column("nombre")]
    [StringLength(100)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [Column("tipo_documento")]
    [StringLength(20)]
    [Unicode(false)]
    public string? TipoDocumento { get; set; }

    [Column("num_documento")]
    [StringLength(20)]
    [Unicode(false)]
    public string? NumDocumento { get; set; }

    [Column("direccion")]
    [StringLength(70)]
    [Unicode(false)]
    public string? Direccion { get; set; }

    [Column("telefono")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Telefono { get; set; }

    [Column("email")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [InverseProperty("IdproveedorNavigation")]
    public virtual ICollection<Ingreso> Ingresos { get; set; } = new List<Ingreso>();

    [InverseProperty("IdclienteNavigation")]
    public virtual ICollection<Ventum> Venta { get; set; } = new List<Ventum>();
}

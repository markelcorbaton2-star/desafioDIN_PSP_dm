using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APP1_Proyecto_DIN_PSP.Models;

[Table("proveedores")]
public partial class Proveedore
{
    [Key]
    [Column("id_proveedor")]
    public int IdProveedor { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Column("telefono")]
    [StringLength(20)]
    public string Telefono { get; set; } = null!;

    [InverseProperty("IdProveedorNavigation")]
    public virtual ICollection<Ingrediente> Ingredientes { get; set; } = new List<Ingrediente>();
}

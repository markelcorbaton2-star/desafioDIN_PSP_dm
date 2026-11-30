using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APP1_Proyecto_DIN_PSP.Models;

[Table("ingredientes")]
[Index("IdProveedor", Name = "FK_Ingrediente_Proveedor")]
public partial class Ingrediente
{
    [Key]
    [Column("id_ingrediente")]
    public int IdIngrediente { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Column("stock")]
    public int Stock { get; set; }

    [Column("id_proveedor")]
    public int IdProveedor { get; set; }

    [ForeignKey("IdProveedor")]
    [InverseProperty("Ingredientes")]
    public virtual Proveedore IdProveedorNavigation { get; set; } = null!;

    [InverseProperty("IdIngredienteNavigation")]
    public virtual ICollection<Platoingrediente> Platoingredientes { get; set; } = new List<Platoingrediente>();
}

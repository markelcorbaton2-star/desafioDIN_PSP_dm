using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APP1_Proyecto_DIN_PSP.Models;

[PrimaryKey("IdPlato", "IdIngrediente")]
[Table("platoingredientes")]
[Index("IdIngrediente", Name = "FK_Detalle_Ingrediente")]
public partial class Platoingrediente
{
    [Key]
    [Column("id_plato")]
    public int IdPlato { get; set; }

    [Key]
    [Column("id_ingrediente")]
    public int IdIngrediente { get; set; }

    [Column("cantidad_necesaria")]
    [Precision(10, 2)]
    public decimal CantidadNecesaria { get; set; }

    [ForeignKey("IdIngrediente")]
    [InverseProperty("Platoingredientes")]
    public virtual Ingrediente IdIngredienteNavigation { get; set; } = null!;

    [ForeignKey("IdPlato")]
    [InverseProperty("Platoingredientes")]
    public virtual Plato IdPlatoNavigation { get; set; } = null!;
}

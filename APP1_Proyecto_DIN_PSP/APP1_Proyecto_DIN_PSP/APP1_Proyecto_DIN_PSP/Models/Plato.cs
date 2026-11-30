using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APP1_Proyecto_DIN_PSP.Models;

[Table("platos")]
public partial class Plato
{
    [Key]
    [Column("id_plato")]
    public int IdPlato { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Column("precio")]
    [Precision(10, 2)]
    public decimal Precio { get; set; }

    [InverseProperty("IdPlatoNavigation")]
    public virtual ICollection<Detallepedido> Detallepedidos { get; set; } = new List<Detallepedido>();

    [InverseProperty("IdPlatoNavigation")]
    public virtual ICollection<Platoingrediente> Platoingredientes { get; set; } = new List<Platoingrediente>();
}

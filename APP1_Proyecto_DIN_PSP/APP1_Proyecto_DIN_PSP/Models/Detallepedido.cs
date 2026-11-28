using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APP1_Proyecto_DIN_PSP.Models;

[PrimaryKey("IdPedido", "IdPlato")]
[Table("detallepedidos")]
[Index("IdPlato", Name = "FK_DetallePedido_Plato")]
public partial class Detallepedido
{
    [Key]
    [Column("id_pedido")]
    public int IdPedido { get; set; }

    [Key]
    [Column("id_plato")]
    public int IdPlato { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [ForeignKey("IdPedido")]
    [InverseProperty("Detallepedidos")]
    public virtual Pedido IdPedidoNavigation { get; set; } = null!;

    [ForeignKey("IdPlato")]
    [InverseProperty("Detallepedidos")]
    public virtual Plato IdPlatoNavigation { get; set; } = null!;
}

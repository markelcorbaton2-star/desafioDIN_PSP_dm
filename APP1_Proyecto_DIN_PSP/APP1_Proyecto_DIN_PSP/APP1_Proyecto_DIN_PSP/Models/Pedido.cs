using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APP1_Proyecto_DIN_PSP.Models;

[Table("pedidos")]
[Index("IdCliente", Name = "FK_Pedido_Cliente")]
[Index("IdEmpleado", Name = "FK_Pedido_Empleado")]
public partial class Pedido
{
    [Key]
    [Column("id_pedido")]
    public int IdPedido { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Column("fecha_pedido")]
    public DateOnly FechaPedido { get; set; }

    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [Column("id_empleado")]
    public int IdEmpleado { get; set; }

    [InverseProperty("IdPedidoNavigation")]
    public virtual ICollection<Detallepedido> Detallepedidos { get; set; } = new List<Detallepedido>();

    [ForeignKey("IdCliente")]
    [InverseProperty("Pedidos")]
    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdEmpleado")]
    [InverseProperty("Pedidos")]
    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}

using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace APP1_Proyecto_DIN_PSP.Models;

public partial class EscuelaBasicContext : DbContext
{
    public EscuelaBasicContext()
    {
    }

    public EscuelaBasicContext(DbContextOptions<EscuelaBasicContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Detallepedido> Detallepedidos { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<Ingrediente> Ingredientes { get; set; }

    public virtual DbSet<Pedido> Pedidos { get; set; }

    public virtual DbSet<Plato> Platos { get; set; }

    public virtual DbSet<Platoingrediente> Platoingredientes { get; set; }

    public virtual DbSet<Proveedore> Proveedores { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=RESTAURANTE;user=root;password=1234", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.4.0-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PRIMARY");

            entity.Property(e => e.IdCliente).ValueGeneratedNever();
        });

        modelBuilder.Entity<Detallepedido>(entity =>
        {
            entity.HasKey(e => new { e.IdPedido, e.IdPlato })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.HasOne(d => d.IdPedidoNavigation).WithMany(p => p.Detallepedidos).HasConstraintName("FK_DetallePedido_Pedido");

            entity.HasOne(d => d.IdPlatoNavigation).WithMany(p => p.Detallepedidos).HasConstraintName("FK_DetallePedido_Plato");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado).HasName("PRIMARY");
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(e => e.IdFactura).HasName("PRIMARY");

            entity.Property(e => e.IdFactura).ValueGeneratedNever();

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Facturas).HasConstraintName("FK_Factura_Cliente");
        });

        modelBuilder.Entity<Ingrediente>(entity =>
        {
            entity.HasKey(e => e.IdIngrediente).HasName("PRIMARY");

            entity.Property(e => e.IdIngrediente).ValueGeneratedNever();

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Ingredientes).HasConstraintName("FK_Ingrediente_Proveedor");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.IdPedido).HasName("PRIMARY");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Pedidos).HasConstraintName("FK_Pedido_Cliente");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Pedidos).HasConstraintName("FK_Pedido_Empleado");
        });

        modelBuilder.Entity<Plato>(entity =>
        {
            entity.HasKey(e => e.IdPlato).HasName("PRIMARY");

            entity.Property(e => e.IdPlato).ValueGeneratedNever();
        });

        modelBuilder.Entity<Platoingrediente>(entity =>
        {
            entity.HasKey(e => new { e.IdPlato, e.IdIngrediente })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.HasOne(d => d.IdIngredienteNavigation).WithMany(p => p.Platoingredientes).HasConstraintName("FK_Detalle_Ingrediente");

            entity.HasOne(d => d.IdPlatoNavigation).WithMany(p => p.Platoingredientes).HasConstraintName("FK_Detalle_Plato");
        });

        modelBuilder.Entity<Proveedore>(entity =>
        {
            entity.HasKey(e => e.IdProveedor).HasName("PRIMARY");

            entity.Property(e => e.IdProveedor).ValueGeneratedNever();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

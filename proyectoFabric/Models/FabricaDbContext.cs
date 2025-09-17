using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace proyectoFabric.Models;

public partial class FabricaDbContext : DbContext
{
    public FabricaDbContext()
    {
    }

    public FabricaDbContext(DbContextOptions<FabricaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Etapaproduccion> Etapaproduccions { get; set; }

    public virtual DbSet<Evaluacionproveedor> Evaluacionproveedors { get; set; }

    public virtual DbSet<Inspeccioncalidad> Inspeccioncalidads { get; set; }

    public virtual DbSet<Inventario> Inventarios { get; set; }

    public virtual DbSet<Movimientoinventario> Movimientoinventarios { get; set; }

    public virtual DbSet<Produccion> Produccions { get; set; }

    public virtual DbSet<Produccionetapa> Produccionetapas { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Productodefectuoso> Productodefectuosos { get; set; }

    public virtual DbSet<Proveedor> Proveedors { get; set; }

    public virtual DbSet<Proveedorproducto> Proveedorproductos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=fabrica_db;user=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.4.32-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Etapaproduccion>(entity =>
        {
            entity.HasKey(e => e.IdEtapa).HasName("PRIMARY");

            entity.ToTable("etapaproduccion");

            entity.Property(e => e.IdEtapa)
                .HasColumnType("int(11)")
                .HasColumnName("id_etapa");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.NombreEtapa)
                .HasMaxLength(50)
                .HasColumnName("nombre_etapa");
        });

        modelBuilder.Entity<Evaluacionproveedor>(entity =>
        {
            entity.HasKey(e => e.IdEvaluacion).HasName("PRIMARY");

            entity.ToTable("evaluacionproveedor");

            entity.HasIndex(e => e.IdProveedor, "id_proveedor");

            entity.Property(e => e.IdEvaluacion)
                .HasColumnType("int(11)")
                .HasColumnName("id_evaluacion");
            entity.Property(e => e.Comentarios)
                .HasColumnType("text")
                .HasColumnName("comentarios");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.IdProveedor)
                .HasColumnType("int(11)")
                .HasColumnName("id_proveedor");
            entity.Property(e => e.Puntaje)
                .HasColumnType("int(11)")
                .HasColumnName("puntaje");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Evaluacionproveedors)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("evaluacionproveedor_ibfk_1");
        });

        modelBuilder.Entity<Inspeccioncalidad>(entity =>
        {
            entity.HasKey(e => e.IdInspeccion).HasName("PRIMARY");

            entity.ToTable("inspeccioncalidad");

            entity.HasIndex(e => e.IdProduccionEtapa, "id_produccion_etapa");

            entity.Property(e => e.IdInspeccion)
                .HasColumnType("int(11)")
                .HasColumnName("id_inspeccion");
            entity.Property(e => e.FechaInspeccion)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("fecha_inspeccion");
            entity.Property(e => e.IdProduccionEtapa)
                .HasColumnType("int(11)")
                .HasColumnName("id_produccion_etapa");
            entity.Property(e => e.Inspector)
                .HasMaxLength(100)
                .HasColumnName("inspector");
            entity.Property(e => e.Observaciones)
                .HasColumnType("text")
                .HasColumnName("observaciones");
            entity.Property(e => e.Resultado)
                .HasColumnType("enum('aprobado','rechazado')")
                .HasColumnName("resultado");

            entity.HasOne(d => d.IdProduccionEtapaNavigation).WithMany(p => p.Inspeccioncalidads)
                .HasForeignKey(d => d.IdProduccionEtapa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inspeccioncalidad_ibfk_1");
        });

        modelBuilder.Entity<Inventario>(entity =>
        {
            entity.HasKey(e => e.IdInventario).HasName("PRIMARY");

            entity.ToTable("inventario");

            entity.HasIndex(e => e.IdProducto, "id_producto");

            entity.Property(e => e.IdInventario)
                .HasColumnType("int(11)")
                .HasColumnName("id_inventario");
            entity.Property(e => e.IdProducto)
                .HasColumnType("int(11)")
                .HasColumnName("id_producto");
            entity.Property(e => e.StockActual)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("stock_actual");
            entity.Property(e => e.StockMinimo)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("stock_minimo");
            entity.Property(e => e.Ubicacion)
                .HasMaxLength(100)
                .HasColumnName("ubicacion");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Inventarios)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventario_ibfk_1");
        });

        modelBuilder.Entity<Movimientoinventario>(entity =>
        {
            entity.HasKey(e => e.IdMovimiento).HasName("PRIMARY");

            entity.ToTable("movimientoinventario");

            entity.HasIndex(e => e.IdProducto, "id_producto");

            entity.Property(e => e.IdMovimiento)
                .HasColumnType("int(11)")
                .HasColumnName("id_movimiento");
            entity.Property(e => e.Cantidad)
                .HasColumnType("int(11)")
                .HasColumnName("cantidad");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.IdProducto)
                .HasColumnType("int(11)")
                .HasColumnName("id_producto");
            entity.Property(e => e.Motivo)
                .HasMaxLength(100)
                .HasColumnName("motivo");
            entity.Property(e => e.Tipo)
                .HasColumnType("enum('entrada','salida')")
                .HasColumnName("tipo");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Movimientoinventarios)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("movimientoinventario_ibfk_1");
        });

        modelBuilder.Entity<Produccion>(entity =>
        {
            entity.HasKey(e => e.IdProduccion).HasName("PRIMARY");

            entity.ToTable("produccion");

            entity.HasIndex(e => e.CodigoOrden, "codigo_orden").IsUnique();

            entity.HasIndex(e => e.IdProducto, "id_producto");

            entity.Property(e => e.IdProduccion)
                .HasColumnType("int(11)")
                .HasColumnName("id_produccion");
            entity.Property(e => e.CantidadProducida)
                .HasColumnType("int(11)")
                .HasColumnName("cantidad_producida");
            entity.Property(e => e.CantidadProgramada)
                .HasColumnType("int(11)")
                .HasColumnName("cantidad_programada");
            entity.Property(e => e.CodigoOrden)
                .HasMaxLength(50)
                .HasColumnName("codigo_orden");
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'planificado'")
                .HasColumnType("enum('planificado','en_proceso','finalizado')")
                .HasColumnName("estado");
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio");
            entity.Property(e => e.IdProducto)
                .HasColumnType("int(11)")
                .HasColumnName("id_producto");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Produccions)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("produccion_ibfk_1");
        });

        modelBuilder.Entity<Produccionetapa>(entity =>
        {
            entity.HasKey(e => e.IdProduccionEtapa).HasName("PRIMARY");

            entity.ToTable("produccionetapa");

            entity.HasIndex(e => e.IdEtapa, "id_etapa");

            entity.HasIndex(e => e.IdProduccion, "id_produccion");

            entity.Property(e => e.IdProduccionEtapa)
                .HasColumnType("int(11)")
                .HasColumnName("id_produccion_etapa");
            entity.Property(e => e.Estado)
                .HasDefaultValueSql("'pendiente'")
                .HasColumnType("enum('pendiente','en_proceso','completado')")
                .HasColumnName("estado");
            entity.Property(e => e.FechaFin)
                .HasColumnType("datetime")
                .HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("fecha_inicio");
            entity.Property(e => e.IdEtapa)
                .HasColumnType("int(11)")
                .HasColumnName("id_etapa");
            entity.Property(e => e.IdProduccion)
                .HasColumnType("int(11)")
                .HasColumnName("id_produccion");

            entity.HasOne(d => d.IdEtapaNavigation).WithMany(p => p.Produccionetapas)
                .HasForeignKey(d => d.IdEtapa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("produccionetapa_ibfk_2");

            entity.HasOne(d => d.IdProduccionNavigation).WithMany(p => p.Produccionetapas)
                .HasForeignKey(d => d.IdProduccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("produccionetapa_ibfk_1");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PRIMARY");

            entity.ToTable("producto");

            entity.Property(e => e.IdProducto)
                .HasColumnType("int(11)")
                .HasColumnName("id_producto");
            entity.Property(e => e.CostoUnitario)
                .HasPrecision(10, 2)
                .HasColumnName("costo_unitario");
            entity.Property(e => e.NombreProducto)
                .HasMaxLength(100)
                .HasColumnName("nombre_producto");
            entity.Property(e => e.Tipo)
                .HasColumnType("enum('materia_prima','terminado')")
                .HasColumnName("tipo");
            entity.Property(e => e.UnidadMedida)
                .HasMaxLength(20)
                .HasColumnName("unidad_medida");
        });

        modelBuilder.Entity<Productodefectuoso>(entity =>
        {
            entity.HasKey(e => e.IdDefecto).HasName("PRIMARY");

            entity.ToTable("productodefectuoso");

            entity.HasIndex(e => e.IdInspeccion, "id_inspeccion");

            entity.HasIndex(e => e.IdProducto, "id_producto");

            entity.Property(e => e.IdDefecto)
                .HasColumnType("int(11)")
                .HasColumnName("id_defecto");
            entity.Property(e => e.CantidadDefectuosa)
                .HasColumnType("int(11)")
                .HasColumnName("cantidad_defectuosa");
            entity.Property(e => e.DescripcionDefecto)
                .HasColumnType("text")
                .HasColumnName("descripcion_defecto");
            entity.Property(e => e.IdInspeccion)
                .HasColumnType("int(11)")
                .HasColumnName("id_inspeccion");
            entity.Property(e => e.IdProducto)
                .HasColumnType("int(11)")
                .HasColumnName("id_producto");

            entity.HasOne(d => d.IdInspeccionNavigation).WithMany(p => p.Productodefectuosos)
                .HasForeignKey(d => d.IdInspeccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("productodefectuoso_ibfk_1");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Productodefectuosos)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("productodefectuoso_ibfk_2");
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.IdProveedor).HasName("PRIMARY");

            entity.ToTable("proveedor");

            entity.Property(e => e.IdProveedor)
                .HasColumnType("int(11)")
                .HasColumnName("id_proveedor");
            entity.Property(e => e.Contacto)
                .HasMaxLength(100)
                .HasColumnName("contacto");
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .HasColumnName("direccion");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Proveedorproducto>(entity =>
        {
            entity.HasKey(e => e.IdProveedorProducto).HasName("PRIMARY");

            entity.ToTable("proveedorproducto");

            entity.HasIndex(e => e.IdProducto, "id_producto");

            entity.HasIndex(e => e.IdProveedor, "id_proveedor");

            entity.Property(e => e.IdProveedorProducto)
                .HasColumnType("int(11)")
                .HasColumnName("id_proveedor_producto");
            entity.Property(e => e.IdProducto)
                .HasColumnType("int(11)")
                .HasColumnName("id_producto");
            entity.Property(e => e.IdProveedor)
                .HasColumnType("int(11)")
                .HasColumnName("id_proveedor");
            entity.Property(e => e.Precio)
                .HasPrecision(10, 2)
                .HasColumnName("precio");
            entity.Property(e => e.TiempoEntrega)
                .HasColumnType("int(11)")
                .HasColumnName("tiempo_entrega");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Proveedorproductos)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("proveedorproducto_ibfk_2");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Proveedorproductos)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("proveedorproducto_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

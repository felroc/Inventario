using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asignaciones> Asignaciones { get; set; }

    public virtual DbSet<Dispositivos> Dispositivos { get; set; }

    public virtual DbSet<Divisiones> Divisiones { get; set; }

    public virtual DbSet<Empleados> Empleados { get; set; }

    public virtual DbSet<Empresas> Empresas { get; set; }

    public virtual DbSet<Estados> Estados { get; set; }

    public virtual DbSet<Marcas> Marcas { get; set; }

    public virtual DbSet<Modelos> Modelos { get; set; }

    public virtual DbSet<Operadoras> Operadoras { get; set; }

    public virtual DbSet<Ubicaciones> Ubicaciones { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asignaciones>(entity =>
        {
            entity.HasKey(e => new {e.AsignacionId, e.DispositivoId, e.EmpleadoId }).HasName("Asignaciones_PK");

            entity.Property(e => e.AsignacionId).ValueGeneratedOnAdd();

            entity.HasOne(d => d.Dispositivo).WithMany(p => p.Asignaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Dispositivos_Asignaciones_FK1");

            entity.HasOne(d => d.Empleado).WithMany(p => p.Asignaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Empleados_Asignaciones_FK1");
        });

        modelBuilder.Entity<Dispositivos>(entity =>
        {
            entity.HasKey(e => e.DispositivoId).HasName("Dispositivos_PK");

            entity.HasOne(d => d.CodEstadoNavigation).WithMany(p => p.Dispositivos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Estados_Dispositivos_FK1");

            entity.HasOne(d => d.Operadora).WithMany(p => p.Dispositivos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Operadoras_Dispositivos_FK1");

            entity.HasOne(d => d.Modelos)
                .WithMany(p => p.Dispositivos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Modelos_Dispositivos_FK1");
        });

        modelBuilder.Entity<Divisiones>(entity =>
        {
            entity.HasKey(e => e.DivisionId).HasName("Divisiones_PK");

            entity.Property(e => e.DivisionId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Empleados>(entity =>
        {
            entity.HasKey(e => e.EmpleadoId).HasName("Empleados_PK");

            entity.HasOne(d => d.Division).WithMany(p => p.Empleados)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Divisiones_Empleados_FK1");

            entity.HasOne(d => d.Empresa).WithMany(p => p.Empleados)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Empresas_Empleados_FK1");

            entity.HasOne(d => d.Ubicacion).WithMany(p => p.Empleados)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Ubicaciones_Empleados_FK1");
        });

        modelBuilder.Entity<Empresas>(entity =>
        {
            entity.HasKey(e => e.EmpresaId).HasName("Empresas_PK");

            entity.Property(e => e.EmpresaId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Estados>(entity =>
        {
            entity.HasKey(e => e.CodEstado).HasName("Estados_PK");
        });

        modelBuilder.Entity<Marcas>(entity =>
        {
            entity.HasKey(e => e.MarcaId).HasName("Marcas_PK");

            entity.Property(e => e.MarcaId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Modelos>(entity =>
        {
            entity.HasKey(e => new { e.ModeloId, e.MarcaId }).HasName("Modelos_PK");

            entity.Property(e => e.ModeloId).ValueGeneratedOnAdd();

            entity.HasOne(d => d.Marca).WithMany(p => p.Modelos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Marcas_Modelos_FK1");
        });

        modelBuilder.Entity<Operadoras>(entity =>
        {
            entity.HasKey(e => e.OperadoraId).HasName("Operadoras_PK");

            entity.Property(e => e.OperadoraId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Ubicaciones>(entity =>
        {
            entity.HasKey(e => e.UbicacionId).HasName("Ubicaciones_PK");

            entity.Property(e => e.UbicacionId).ValueGeneratedOnAdd();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

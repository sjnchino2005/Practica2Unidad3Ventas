using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Practica2Unidad3Ventas.Models;
using System;
using System.Collections.Generic;

namespace Practica2Unidad3Ventas.Data;

public partial class Practica2U3VentasContext : IdentityDbContext
{
    public Practica2U3VentasContext()
    {
    }

    public Practica2U3VentasContext(DbContextOptions<Practica2U3VentasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Articulo> Articulos { get; set; }

    public virtual DbSet<Categorium> Categoria { get; set; }

    public virtual DbSet<DetalleIngreso> DetalleIngresos { get; set; }

    public virtual DbSet<DetalleVentum> DetalleVenta { get; set; }

    public virtual DbSet<Ingreso> Ingresos { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<Ventum> Venta { get; set; }

   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Articulo>(entity =>
        {
            entity.HasKey(e => e.Idarticulo).HasName("PK__articulo__BCE2F8F74A9D0E93");

            entity.Property(e => e.Estado).HasDefaultValue(true);

            entity.HasOne(d => d.IdcategoriaNavigation).WithMany(p => p.Articulos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__articulo__idcate__3D5E1FD2");
        });

        modelBuilder.Entity<Categorium>(entity =>
        {
            entity.HasKey(e => e.Idcategoria).HasName("PK__categori__140587C72B619545");

            entity.Property(e => e.Estado).HasDefaultValue(true);
        });

        modelBuilder.Entity<DetalleIngreso>(entity =>
        {
            entity.HasKey(e => e.IddetalleIngreso).HasName("PK__detalle___55124CDB9466C116");

            entity.HasOne(d => d.IdarticuloNavigation).WithMany(p => p.DetalleIngresos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__detalle_i__idart__45F365D3");

            entity.HasOne(d => d.IdingresoNavigation).WithMany(p => p.DetalleIngresos).HasConstraintName("FK__detalle_i__iding__44FF419A");
        });

        modelBuilder.Entity<DetalleVentum>(entity =>
        {
            entity.HasKey(e => e.IddetalleVenta).HasName("PK__detalle___5CEC164840182F71");

            entity.HasOne(d => d.IdarticuloNavigation).WithMany(p => p.DetalleVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__detalle_v__idart__4CA06362");

            entity.HasOne(d => d.IdventaNavigation).WithMany(p => p.DetalleVenta).HasConstraintName("FK__detalle_v__idven__4BAC3F29");
        });

        modelBuilder.Entity<Ingreso>(entity =>
        {
            entity.HasKey(e => e.Idingreso).HasName("PK__ingreso__60BD709A8F720D5D");

            entity.HasOne(d => d.IdproveedorNavigation).WithMany(p => p.Ingresos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ingreso__idprove__4222D4EF");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.Idpersona).HasName("PK__persona__5C5C1E283A323867");
        });

        modelBuilder.Entity<Ventum>(entity =>
        {
            entity.HasKey(e => e.Idventa).HasName("PK__venta__F82D1AFBAFA33441");

            entity.HasOne(d => d.IdclienteNavigation).WithMany(p => p.Venta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__venta__idcliente__48CFD27E");
        });

        OnModelCreatingPartial(modelBuilder);


        //SEDEERS
        string ADMIN_ID = "5d4725d6-6dc4-4d3f-ab81-dda36159300e";
        string ROLE_ID = "341743f0-asd2–42de-afbf-59kmkkmk72cf6";

        //seed admin role
        modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole
        {
            Name = "Adminastrador",
            NormalizedName = "ADMINASTRADOR",
            Id = ROLE_ID,
            ConcurrencyStamp = ROLE_ID
        });

        //seed  Role Ventas
        string ROLE_ID_VENTAS = "341fa8fc-6570-44a5-9f02-e8c2e4d90037";
        modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole
        {
            Name = "Ventas",
            NormalizedName = "VENTAS",
            Id = ROLE_ID_VENTAS,
            ConcurrencyStamp = ROLE_ID_VENTAS
        });

        //create user
        var appUser = new IdentityUser
        {
            Id = ADMIN_ID,
            Email = "admin@email.com",
            EmailConfirmed = true,
            UserName = "admin@email.com",
            NormalizedUserName = "ADMIN@EMAIL.COM",
        };

        //set user password
        PasswordHasher<IdentityUser> ph = new PasswordHasher<IdentityUser>();
        appUser.PasswordHash = ph.HashPassword(appUser, "Men1234");

        //seed user
        modelBuilder.Entity<IdentityUser>().HasData(appUser);

        //set user role to admint
        modelBuilder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
        {
            RoleId = ROLE_ID,
            UserId = ADMIN_ID
        });
    }


    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Collections.Generic;
using ProyectoMedicoDAL.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ProyectoMedicoDAL.Data;

public partial class ProyectoMedicoDbContext : DbContext
{
    public ProyectoMedicoDbContext()
    {
    }

    public ProyectoMedicoDbContext(DbContextOptions<ProyectoMedicoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    /*
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning Para proteger información sensible, es recomendable mover el connection string fuera del código fuente.
        => optionsBuilder.UseSqlite("Data Source=medicosdb.db");
    */

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");

            entity.HasOne(d => d.Categoria)
                .WithMany(p => p.Productos)
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
            // No permite eliminar categoría si tiene productos
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
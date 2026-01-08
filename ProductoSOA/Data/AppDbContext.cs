using Microsoft.EntityFrameworkCore;
using ProductoSOA.Models;

namespace ProductoSOA.Data
{
	public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
	{
		public DbSet<Producto> Productos { get; set; }

		public DbSet<Tipo_Producto> Tipo_Productos { get; set; }
		
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Producto>().ToTable("Producto");
			modelBuilder.Entity<Producto>().Property(c => c.Id).HasColumnName("id");
			modelBuilder.Entity<Producto>().Property(c => c.IdTipo).HasColumnName("id_tipo");
			modelBuilder.Entity<Producto>().Property(c => c.Descripcion).HasColumnName("descripcion");
			modelBuilder.Entity<Producto>().Property(c => c.Valor).HasColumnName("valor");
			modelBuilder.Entity<Producto>().Property(c => c.Costo).HasColumnName("costo");
			
			modelBuilder.Entity<Tipo_Producto>().ToTable("Tipo_Producto");
			modelBuilder.Entity<Tipo_Producto>().Property(c => c.Id).HasColumnName("id");
			modelBuilder.Entity<Tipo_Producto>().Property(c => c.Tipo).HasColumnName("tipo");

			modelBuilder.Entity<Producto>()
				.HasOne(p => p.TipoProducto)
				.WithMany(t => t.Productos)
				.HasForeignKey(p => p.IdTipo)
				.HasConstraintName("FK_Producto_TipoProducto")
				.OnDelete(DeleteBehavior.Cascade);
		}
	}
}
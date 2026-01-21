using Microsoft.EntityFrameworkCore;

namespace TreinoWebApi;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ListaCompras> ListasCompras { get; set; }
    public DbSet<Item> Item { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ListaCompras>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired();
            entity.Property(e => e.DataCriacao).HasColumnName("Data_Criacao");

            entity
                .HasMany(e => e.Itens)
                .WithOne()
                .HasForeignKey(i => i.ListaComprasId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired();
            entity.Property(e => e.Quantidade).IsRequired();
        });
    }
}
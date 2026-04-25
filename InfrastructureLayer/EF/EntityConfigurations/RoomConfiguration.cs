using DDD.EscapeRoom.Core.DomainModelLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDD.EscapeRoom.Core.InfrastructureLayer.EF.EntityConfigurations
{
    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> roomConfiguration)
        {
            // ustawianie klucza głównego
            roomConfiguration.HasKey(r => r.Id);

            // klucz tabeli nie będzie generowany przez EF
            roomConfiguration.Property(r => r.Id).ValueGeneratedNever();

            // nazwa pokoju ma być unikalna
            roomConfiguration.HasIndex(r => r.Name).IsUnique();

            // wykluczenie DomainsEvents z modelu relacyjnego
            roomConfiguration.Ignore(c => c.DomainEvents);

            // mechanizm OwnOne dodaje nowe pola do wyjściowej tabeli 
            roomConfiguration.OwnsOne(r => r.UnitPrice);

            // Komentarze jako owned collection (OwnsMany) — przechowywane w tabeli Comments
            // z FK do Room
            roomConfiguration.OwnsMany(r => r.Comments, cb =>
            {
                // Comment jest encją z własnym domenowym Id (dziedziczy po Entity)
                // Id jest nadawane przez domenę, nie przez bazę danych
                cb.HasKey(c => c.Id);
                cb.Property(c => c.Id).ValueGeneratedNever();

                // Entity ma DomainEvents — Comment ich nie używa, pomijamy w modelu relacyjnym
                cb.Ignore(c => c.DomainEvents);

                cb.Property(c => c.Title).IsRequired();
                cb.Property(c => c.Text).IsRequired();
                cb.Property(c => c.Rating).IsRequired();
                cb.Property(c => c.CreatedAt).IsRequired();

                // Snapshot autora jako OwnsOne wewnątrz OwnsMany
                cb.OwnsOne(c => c.Player, pb =>
                {
                    pb.Property(p => p.PlayerId).HasColumnName("Player_PlayerId");
                    pb.Property(p => p.Name).HasColumnName("Player_Name");
                });

                cb.WithOwner().HasForeignKey("RoomId");
                cb.ToTable("Comments");
            });
        }
    }
}

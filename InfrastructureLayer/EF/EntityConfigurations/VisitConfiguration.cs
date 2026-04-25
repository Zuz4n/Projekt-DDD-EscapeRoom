using DDD.EscapeRoom.Core.DomainModelLayer.Models;
using DDD.SharedKernel.DomainModelLayer.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDD.EscapeRoom.Core.InfrastructureLayer.EF.EntityConfigurations
{
    public class VisitConfiguration : IEntityTypeConfiguration<Visit>
    {
        public void Configure(EntityTypeBuilder<Visit> visitConfiguration)
        {
            visitConfiguration.HasKey(v => v.Id);
            visitConfiguration.Property(v => v.Id).ValueGeneratedNever();

            // wykluczenie DomainEvents z modelu relacyjnego
            visitConfiguration.Ignore(v => v.DomainEvents);

            // PlannedFinish jest właściwością pochodną (Started + PlannedDuration) — nie mapujemy do bazy
            visitConfiguration.Ignore(v => v.PlannedFinishAt);

            visitConfiguration.OwnsOne(v => v.TotalAmount, m =>
            {
                m.Property(x => x.Amount).HasColumnName("TotalAmount_Amount");
                m.Property(x => x.Currency).HasColumnName("TotalAmount_Currency");
            });

            // Snapshot gracza — przechowywany w kolumnach tabeli Visits
            // Dzięki temu wizyta nie zależy od aktualnego stanu agregatu Player
            visitConfiguration.OwnsOne(v => v.Player, pb =>
            {
                pb.Property(p => p.PlayerId).HasColumnName("Player_PlayerId");
                pb.Property(p => p.Name).HasColumnName("Player_Name");
                pb.Property(p => p.Email).HasColumnName("Player_Email");
            });

            // Snapshot pokoju — UnitPrice zamrożona w chwili wejścia do pokoju
            // Zmiana cennika nie wpływa na trwające ani zakończone wizyty
            visitConfiguration.OwnsOne(v => v.Room, rb =>
            {
                rb.Property(r => r.RoomId).HasColumnName("Room_RoomId");
                rb.Property(r => r.Name).HasColumnName("Room_Name");
                rb.Property(r => r.Level).HasColumnName("Room_Level");

                // zagnieżdżony owned type Money wewnątrz VisitedRoom
                rb.OwnsOne(r => r.UnitPrice, up =>
                {
                    up.Property(m => m.Amount).HasColumnName("Room_UnitPrice_Amount");
                    up.Property(m => m.Currency).HasColumnName("Room_UnitPrice_Currency");
                });
            });
        }
    }
}

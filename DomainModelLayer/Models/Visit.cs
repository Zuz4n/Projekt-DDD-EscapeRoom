using DDD.EscapeRoom.Core.DomainModelLayer.Events;
using DDD.EscapeRoom.Core.DomainModelLayer.Interfaces;
using DDD.SharedKernel.DomainModelLayer;
using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Models
{
    /// <summary>
    /// Agregat reprezentujący wizytę gracza w pokoju zagadek.
    /// Łączy gracza z pokojem poprzez snapshoty (VisitingPlayer, VisitedRoom),
    /// dzięki czemu jest niezależny od późniejszych zmian danych gracza i pokoju.
    /// Przechowuje wykupiony czas sesji, rzeczywisty czas pobytu oraz stan rozliczenia.
    /// </summary>
    public class Visit : Entity, IAggregateRoot
    {
        public DateTime StartedAt { get; protected set; }
        public DateTime? FinishedAt { get; protected set; }

        // Wykupiony czas sesji w minutach — podstawa naliczania opłaty.
        // Niezależny od rzeczywistego czasu spędzonego w pokoju.
        public int PlannedDuration { get; protected set; }

        // Pochodna: do kiedy pokój jest zarezerwowany (StartedAt + PlannedDuration).
        // Używana przez VisitExtensionService do sprawdzenia dostępności pokoju.
        public DateTime PlannedFinishAt => StartedAt.AddMinutes(PlannedDuration);

        public Money TotalAmount { get; protected set; }

        // Snapshoty agregatów z momentu rozpoczęcia wizyty
        public VisitingPlayer Player { get; protected set; }
        public VisitedRoom Room { get; protected set; }

        private IDiscountPolicy _policy;

        // konstruktor na potrzeby serializacji
        protected Visit() { }

        public Visit(long visitId, VisitedRoom room, VisitingPlayer player, DateTime started, int plannedDuration)
            : base(visitId)
        {
            if (plannedDuration <= 0)
                throw new ArgumentException("Planned duration must be positive.");

            this.StartedAt = started;
            this.Room = room;
            this.Player = player;
            this.PlannedDuration = plannedDuration;
            this.TotalAmount = Room.UnitPrice.MultiplyBy(plannedDuration);  // cena naliczana z góry od wykupionego czasu

            this.AddDomainEvent(new VisitStartedDomainEvent(this));
        }

        public void RegisterPolicy(IDiscountPolicy policy)
        {
            this._policy = policy ?? throw new ArgumentNullException("Empty discount policy");
        }

        public void StopVisit(DateTime finished)
        {
            // inwariant: wizyta może być zakończona tylko raz
            if (this.FinishedAt.HasValue)
                throw new InvalidOperationException("Visit has already been finished.");

            if (finished < StartedAt)
                throw new ArgumentException("Exit date and time is earlier than enter date and time.");

            this.FinishedAt = finished;

            // Total oparty na PlannedDuration — gracz płaci za wykupiony czas,
            // niezależnie czy uciekł szybciej czy potrzebował całego czasu
            if (this._policy != null)
            {
                Money discount = this._policy.CalculateDiscount(this.TotalAmount, this.PlannedDuration, Room.UnitPrice);
                TotalAmount = (discount > TotalAmount) ? new Money(0) : TotalAmount - discount;
            }

            this.AddDomainEvent(new VisitFinishedDomainEvent(this));
        }

        public void Extend(int additionalMinutes)
        {
            // inwariant: można przedłużyć tylko aktywną wizytę
            if (this.FinishedAt.HasValue)
                throw new InvalidOperationException("Cannot extend a finished visit.");
            if (additionalMinutes <= 0)
                throw new ArgumentException("Additional minutes must be positive.");

            this.PlannedDuration += additionalMinutes;

            // przelicz Total — gracz dopłaca za dodatkowy czas
            this.TotalAmount = Room.UnitPrice.MultiplyBy(this.PlannedDuration);
            if (this._policy != null)
            {
                Money discount = this._policy.CalculateDiscount(this.TotalAmount, this.PlannedDuration, Room.UnitPrice);
                TotalAmount = (discount > TotalAmount) ? new Money(0) : TotalAmount - discount;
            }

            this.AddDomainEvent(new VisitExtendedDomainEvent(this, additionalMinutes));
        }
    }
}

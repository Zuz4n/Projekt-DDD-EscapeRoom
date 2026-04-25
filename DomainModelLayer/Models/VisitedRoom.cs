using DDD.SharedKernel.DomainModelLayer.Implementations;
using System.Collections.Generic;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Models
{
    /// <summary>
    /// Snapshot pokoju w momencie rozpoczęcia wizyty.
    /// Kluczowe: UnitPrice jest zamrożona — zmiana cennika nie wpływa na trwające ani zakończone wizyty.
    /// </summary>
    public class VisitedRoom : ValueObject
    {
        public long RoomId { get; private set; }
        public string Name { get; private set; }
        public EscapeRoomLevel Level { get; private set; }
        public Money UnitPrice { get; private set; }

        // konstruktor na potrzeby serializacji
        protected VisitedRoom() { }

        public VisitedRoom(long roomId, string name, EscapeRoomLevel level, Money unitPrice)
        {
            RoomId = roomId;
            Name = name;
            Level = level;
            UnitPrice = unitPrice;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return RoomId;
            yield return UnitPrice;
        }
    }
}


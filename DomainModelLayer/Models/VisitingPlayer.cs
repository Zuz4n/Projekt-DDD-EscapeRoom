using DDD.SharedKernel.DomainModelLayer.Implementations;
using System.Collections.Generic;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Models
{
    /// <summary>
    /// Snapshot gracza w momencie rozpoczęcia wizyty.
    /// Przechowuje dane gracza niezależnie od późniejszych zmian w agregacie Player.
    /// </summary>
    public class VisitingPlayer : ValueObject
    {
        public long PlayerId { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }

        // konstruktor na potrzeby serializacji
        protected VisitingPlayer() { }

        public VisitingPlayer(long playerId, string name, string email)
        {
            PlayerId = playerId;
            Name = name;
            Email = email;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return PlayerId;
        }
    }
}


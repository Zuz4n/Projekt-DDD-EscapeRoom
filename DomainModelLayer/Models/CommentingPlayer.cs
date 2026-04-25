using DDD.SharedKernel.DomainModelLayer.Implementations;
using System.Collections.Generic;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Models
{
    /// <summary>
    /// Snapshot gracza w momencie dodania komentarza.
    /// Dzięki temu komentarz zachowuje autora niezależnie od późniejszych zmian
    /// w agregacie Player (np. zmiana nicku, usunięcie konta).
    /// </summary>
    public class CommentingPlayer : ValueObject
    {
        public long PlayerId { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }

        // konstruktor na potrzeby serializacji
        protected CommentingPlayer() { }

        public CommentingPlayer(long playerId, string name, string email)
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


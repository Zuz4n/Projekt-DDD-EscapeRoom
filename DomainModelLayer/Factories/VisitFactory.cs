using System;
using DDD.EscapeRoom.Core.DomainModelLayer.Models;
using DDD.SharedKernel.DomainModelLayer;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Factories
{
    public class VisitFactory
    {
        private IDomainEventPublisher _domainEventPublisher;

        public VisitFactory(IDomainEventPublisher domainEventPublisher)
        {
            this._domainEventPublisher = domainEventPublisher;
        }

        public Visit Create(long visitId, DateTime enterDateTime, int plannedDuration, Room room, Player player)
        {
            CheckIfPlayerIsActive(player);
            CheckIfRoomIsFree(room);

            // tworzymy snapshoty agregatów — wizyta jest niezależna od późniejszych zmian Room i Player
            var visitedRoom = new VisitedRoom(room.Id, room.Name, room.Level, room.UnitPrice);
            var visitingPlayer = new VisitingPlayer(player.Id, player.Name, player.Email.Value);

            return new Visit(visitId, visitedRoom, visitingPlayer, enterDateTime, plannedDuration);
        }

        private void CheckIfPlayerIsActive(Player player)
        {
            if (player.Status != PlayerStatus.Active)
                throw new Exception($"Player '{player.Id}' is not active");
        }

        private void CheckIfRoomIsFree(Room room)
        {
            if (room.Status != EscapeRoomStatus.Free)
                throw new Exception($"Room '{room.Id}' is not free");
        }
    }
}

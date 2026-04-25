using DDD.EscapeRoom.Core.DomainModelLayer.Models;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Interfaces
{
    public interface IVisitExtensionService
    {
        void Extend(Visit visit, Room room, int additionalMinutes);
    }
}


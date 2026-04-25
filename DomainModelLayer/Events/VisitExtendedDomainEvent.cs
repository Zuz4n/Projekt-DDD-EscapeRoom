using DDD.EscapeRoom.Core.DomainModelLayer.Models;
using DDD.SharedKernel.DomainModelLayer.Implementations;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Events
{
    public class VisitExtendedDomainEvent : DomainEvent
    {
        public Visit Visit { get; private set; }
        public int AdditionalMinutes { get; private set; }

        public VisitExtendedDomainEvent(Visit visit, int additionalMinutes)
        {
            this.Visit = visit;
            this.AdditionalMinutes = additionalMinutes;
        }
    }
}


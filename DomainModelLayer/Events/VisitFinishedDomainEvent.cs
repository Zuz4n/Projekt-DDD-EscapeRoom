using DDD.EscapeRoom.Core.DomainModelLayer.Models;
using DDD.SharedKernel.DomainModelLayer.Implementations;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Events
{
    public class VisitFinishedDomainEvent : DomainEvent
    {
        public Visit Visit { get; private set; }

        public VisitFinishedDomainEvent(Visit visit)
        {
            this.Visit = visit;
        }
    }
}


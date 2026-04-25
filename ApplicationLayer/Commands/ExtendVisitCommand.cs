namespace DDD.EscapeRoom.Core.ApplicationLayer.Commands
{
    public class ExtendVisitCommand
    {
        public long VisitId { get; set; }

        // Liczba dodatkowych minut do dokupienia.
        public int AdditionalMinutes { get; set; }
    }
}


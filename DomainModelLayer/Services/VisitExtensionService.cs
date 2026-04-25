using DDD.EscapeRoom.Core.DomainModelLayer.Interfaces;
using DDD.EscapeRoom.Core.DomainModelLayer.Models;
using System;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Services
{
    // Serwis domenowy: operacja biznesowa obejmująca dwa agregaty — Visit i Room.
    // 
    // Żaden z agregatów nie może samodzielnie podjąć decyzji o przedłużeniu:
    // - Visit wie czy jest aktywna i przelicza nowy koszt
    // - Room wie czy jest zajęty (status Busy) i może potwierdzić że wizyta nadal trwa
    // 
    // Reguła "można przedłużyć tylko aktywną wizytę w zajętym pokoju"
    // jest regułą domenową wykraczającą poza granice jednego agregatu.
    public class VisitExtensionService : IVisitExtensionService
    {
        public void Extend(Visit visit, Room room, int additionalMinutes)
        {
            // reguła domenowa po stronie Room: pokój musi być zajęty
            // (zabezpieczenie przed próbą przedłużenia wizyty w wolnym/zamkniętym pokoju)
            if (room.Status != EscapeRoomStatus.Busy)
                throw new InvalidOperationException(
                    $"Room '{room.Name}' is not busy — cannot extend a visit in a free or closed room.");

            // reguła domenowa po stronie Room: sprawdzamy że przedłużamy właściwy pokój
            if (room.Id != visit.Room.RoomId)
                throw new InvalidOperationException(
                    $"Room '{room.Id}' does not match the room of visit '{visit.Id}'.");

            // delegujemy logikę przedłużenia do agregatu Visit
            // (inwarianty: wizyta aktywna, additionalMinutes > 0, przeliczenie Total)
            visit.Extend(additionalMinutes);
        }
    }
}


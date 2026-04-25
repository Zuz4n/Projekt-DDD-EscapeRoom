using DDD.EscapeRoom.Core.DomainModelLayer.Interfaces;
using DDD.EscapeRoom.Core.DomainModelLayer.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace DDD.EscapeRoom.Core.InfrastructureLayer.EF
{
    public class RoomRepository : Repository<Room>, IRoomRepository
    {
        public RoomRepository(EscapeRoomDbContext context)
            : base(context)
        { }

        public Room GetRoomById(long id)
        {
            // zwraca agregat Room razem z Comments
            // Comments jest kolekcją owned (OwnsMany) — Include potrzebne do śledzenia zmian przez EF
            return _context.Rooms
                .Include(r => r.Comments)
                .Where(r => r.Id == id)
                .FirstOrDefault();
        }

        public Room GetRoomByName(string name)
        {
            return _context.Rooms
                .Include(r => r.Comments)
                .Where(p => p.Name == name)
                .FirstOrDefault();
        }

        public IList<Room> GetAllRooms()
        {
            return _context.Rooms
                .ToList();
        }

    }
}

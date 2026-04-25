using DDD.EscapeRoom.Core.ApplicationLayer.Dto;
using DDD.EscapeRoom.Core.DomainModelLayer.Models;
using System.Linq;

namespace DDD.EscapeRoom.Core.ApplicationLayer.Mappers
{
    public class Mapper
    {
        public CommentDto Map(Comment c)
        {
            return new CommentDto()
            {
                Id = c.Id,
                Title = c.Title,
                Text = c.Text,
                Rating = c.Rating,
                CreatedAt = c.CreatedAt,
                PlayerId = c.Player.PlayerId,
                PlayerName = c.Player.Name,
            };
        }

        public PlayerDto Map(Player p)
        {
            return new PlayerDto()
            {
                Id = p.Id,
                Name = p.Name,
                Email = p.Email.Value,
                Status = (PlayerStatusDto)p.Status,
            };
        }

        public RoomDto Map(Room room)
        {
            return new RoomDto()
            {
                Id = room.Id,
                Name = room.Name,
                AverageRating = room.AverageRating,
                Level = (EscapeRoomLevelDto)room.Level,
                UnitPrice = room.UnitPrice.Amount,
                Status = (RoomStatusDto)room.Status,
            };
        }

        public RoomDetailDto MapDetail(Room room)
        {
            return new RoomDetailDto()
            {
                Id = room.Id,
                Name = room.Name,
                AverageRating = room.AverageRating,
                Level = (EscapeRoomLevelDto)room.Level,
                UnitPrice = room.UnitPrice.Amount,
                Status = (RoomStatusDto)room.Status,
                Comments = room.Comments.Select(c => Map(c)).ToList(),
            };
        }
    }

}

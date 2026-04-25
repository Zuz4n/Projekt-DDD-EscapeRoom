using System.Collections.Generic;

namespace DDD.EscapeRoom.Core.ApplicationLayer.Dto
{
    public class RoomDetailDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public decimal UnitPrice { get; set; }
        public double AverageRating { get; set; }
        public EscapeRoomLevelDto Level { get; set; }
        public RoomStatusDto Status { get; set; }
        public List<CommentDto> Comments { get; set; }
    }
}


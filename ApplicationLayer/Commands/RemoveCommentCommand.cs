namespace DDD.EscapeRoom.Core.ApplicationLayer.Commands
{
    public class RemoveCommentCommand
    {
        public long RoomId { get; set; }
        public long CommentId { get; set; }
    }
}


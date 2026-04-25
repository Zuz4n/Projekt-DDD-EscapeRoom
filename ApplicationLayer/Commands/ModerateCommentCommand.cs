using System.Collections.Generic;

namespace DDD.EscapeRoom.Core.ApplicationLayer.Commands
{
    public class ModerateCommentCommand
    {
        public long RoomId { get; set; }
        public long CommentId { get; set; }
        public IList<string> ForbiddenWords { get; set; }
    }
}


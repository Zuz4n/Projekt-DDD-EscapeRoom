using System.Collections.Generic;
using System.Text;

namespace DDD.EscapeRoom.Core.ApplicationLayer.Commands
{
    public class CreatePlayerCommand
    {
        public long PlayerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}

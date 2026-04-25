using DDD.EscapeRoom.Core.DomainModelLayer.Models;
using System;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Interfaces
{
    public interface IAddCommentService
    {
        // Serwis domenowy: waliduje Player (cross-aggregate), deleguje dodanie do Room
        void AddComment(long commentId, string title, string text, int rating, DateTime created, Room room, Player player);
    }
}
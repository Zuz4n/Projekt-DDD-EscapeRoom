using DDD.SharedKernel.DomainModelLayer;
using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Models
{
    public enum EscapeRoomStatus
    {
        Free = 0,
        Busy = 1,
        Closed = 2
    }

    public enum EscapeRoomLevel
    {
        Beginner = 0,
        Easy,
        Normal,
        Hard,
    }

    /// <summary>
    /// Agregat reprezentujący pokój zagadek.
    /// Odpowiada za zarządzanie statusem pokoju (wolny/zajęty/zamknięty),
    /// oraz kolekcją komentarzy graczy.
    /// Komentarze są częścią tego agregatu — ich cykl życia jest ściśle powiązany z pokojem.
    /// </summary>
    public class Room : Entity, IAggregateRoot
    {
        public string Name { get; protected set; }
        public Money UnitPrice { get; protected set; }
        public double AverageRating { get; protected set; }
        public EscapeRoomLevel Level { get; protected set; }
        public EscapeRoomStatus Status { get; protected set; }


        // komentarze są częścią agregatu Room
        private List<Comment> _comments;
        public IEnumerable<Comment> Comments => _comments.AsReadOnly();

        // konstruktor na potrzeby serializacji
        protected Room()
        { }

        public Room(long roomId, string name, EscapeRoomLevel level, Money unitPrice)
            : base(roomId)
        {
            if (string.IsNullOrEmpty(name)) throw new ArgumentNullException("Room name is empty.");
            if (unitPrice < Money.Zero) throw new ArgumentNullException("Unit price is less then zero.");

            this.Name = name;
            this.Level = level;
            this.AverageRating = 0;
            this.UnitPrice = unitPrice;
            this.Status = EscapeRoomStatus.Free;
            this._comments = new List<Comment>();
        }

        public void EnterTheRoom()
        {
            if (this.Status != EscapeRoomStatus.Free)
                throw new InvalidOperationException($"Room '{this.Name}' is not free.");
            this.Status = EscapeRoomStatus.Busy;
        }

        public void ExitTheRoom()
        {
            if (this.Status != EscapeRoomStatus.Busy)
                throw new InvalidOperationException($"Room '{this.Name}' is not busy.");
            this.Status = EscapeRoomStatus.Free;
        }

        public void AddComment(long commentId, string title, string text, int rating, DateTime created, CommentingPlayer player)
        {
            var comment = new Comment(commentId, title, text, rating, created, player);
            _comments.Add(comment);
            RecalculateAverageRating();
        }

        public void ModerateComment(long commentId, IList<string> forbiddenWords)
        {
            var comment = _comments.FirstOrDefault(c => c.Id == commentId)
                ?? throw new KeyNotFoundException($"Comment '{commentId}' not found in room '{this.Name}'.");
            comment.Moderate(forbiddenWords);
        }

        public void RemoveComment(long commentId)
        {
            var comment = _comments.FirstOrDefault(c => c.Id == commentId)
                ?? throw new KeyNotFoundException($"Comment '{commentId}' not found in room '{this.Name}'.");
            _comments.Remove(comment);
            RecalculateAverageRating();
        }

        private void RecalculateAverageRating()
        {
            AverageRating = _comments.Any()
                ? _comments.Average(c => c.Rating)
                : 0;
        }

    }
}

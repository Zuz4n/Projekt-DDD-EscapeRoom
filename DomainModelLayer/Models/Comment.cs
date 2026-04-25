using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Models
{
    /// <summary>
    /// Komentarz jako encja wewnątrz agregatu Room.
    /// Posiada własne Id domenowe — potrzebne do zewnętrznej moderacji i usuwania.
    /// </summary>
    public class Comment : Entity
    {
        public string Title { get; private set; }
        public string Text { get; private set; }
        public int Rating { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Snapshot autora — komentarz zachowuje dane gracza niezależnie
        // od późniejszych zmian w agregacie Player
        public CommentingPlayer Player { get; private set; }

        // konstruktor na potrzeby serializacji EF Core
        protected Comment() { }

        public Comment(long commentId, string title, string text, int rating, DateTime createdAt, CommentingPlayer player)
            : base(commentId)
        {
            if (String.IsNullOrEmpty(title)) throw new ArgumentNullException("Comment title is null or empty");
            if (String.IsNullOrEmpty(text)) throw new ArgumentNullException("Comment text is null or empty");
            if (rating < 1 || rating > 5) throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");

            Title = title;
            Text = text;
            Rating = rating;
            CreatedAt = createdAt;
            Player = player;
        }

        public void Moderate(IList<string> forbiddenWords)
        {
            if (forbiddenWords == null || !forbiddenWords.Any()) return;

            if (forbiddenWords.Any(w => Title.Contains(w, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Comment title contains forbidden words.");
            if (forbiddenWords.Any(w => Text.Contains(w, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Comment text contains forbidden words.");
        }
    }
}
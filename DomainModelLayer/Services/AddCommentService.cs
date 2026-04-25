using DDD.EscapeRoom.Core.DomainModelLayer.Interfaces;
using DDD.EscapeRoom.Core.DomainModelLayer.Models;
using System;

namespace DDD.EscapeRoom.Core.DomainModelLayer.Services
{
    // Serwis domenowy: operacja obejmująca dwa agregaty — Player i Room.
    //
    // Player: walidacja statusu (gracz nie może być zbanowany)
    // Room: dodanie komentarza + przeliczenie ratingu (Room zarządza swoimi komentarzami)
    //
    // Room sam zarządza kolekcją komentarzy i ratingiem —
    // serwis domenowy jest potrzebny tylko dlatego, że walidacja statusu gracza
    // wykracza poza granicę agregatu Room.
    public class AddCommentService : IAddCommentService
    {
        public void AddComment(long commentId, string title, string text, int rating, DateTime created, Room room, Player player)
        {
            // reguła domenowa po stronie Player: zbanowany gracz nie może komentować
            if (player.Status == PlayerStatus.Banned)
                throw new InvalidOperationException("Banned player cannot add comments.");

            // snapshot autora — komentarz nie zależy od późniejszych zmian w Player
            var commentingPlayer = new CommentingPlayer(player.Id, player.Name, player.Email.Value);

            // delegujemy do agregatu Room — Room sam zarządza komentarzami i ratingiem
            // moderacja treści jest zewnętrzna: wywołaj room.ModerateComment() po dodaniu
            room.AddComment(commentId, title, text, rating, created, commentingPlayer);
        }
    }
}

using DDD.EscapeRoom.Core.ApplicationLayer.Commands;
using DDD.EscapeRoom.Core.ApplicationLayer.Commands.Handlers;
using DDD.EscapeRoom.Core.ApplicationLayer.Dto;
using DDD.EscapeRoom.Core.ApplicationLayer.Queries;
using DDD.EscapeRoom.Core.ApplicationLayer.Queries.Handlers;
using DDD.EscapeRoom.Core.DomainModelLayer.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDD.EscapeRoom.ConsoleTest
{
    public class TestSuit
    {
        private  IServiceProvider _serviceProvide;

        private CommandHandler _commandHandler;
        private QueryHandler _queryHandler;
        
        public TestSuit(IServiceCollection serviceCollection)
        {
            _serviceProvide = serviceCollection.BuildServiceProvider();

            _commandHandler = _serviceProvide.GetRequiredService<CommandHandler>();
            _queryHandler = _serviceProvide.GetRequiredService<QueryHandler>();
        }

        public void Run()
        {
            long roomId1 = 11;
            long roomId2 = 12;
            long player1Id = 21;
            long player2Id = 22;
            long visit1Id = 31;
            long visit2Id = 32;
            long comment1Id = 41;
            long comment2Id = 42;

            // tworzymy pokój zagadek
            _commandHandler.Execute(new CreateRoomCommand()
            {
                RoomId = roomId1,
                Name = "Czary mary",
                Level = RoomLevelCommand.Easy,
                UnitPrice = 100m
            });

            // tworzymy pokój zagadek
            _commandHandler.Execute(new CreateRoomCommand()
            {
                RoomId = roomId2,
                Name = "Hokus pokus",
                Level = RoomLevelCommand.Beginner,
                UnitPrice = 100m
            });

            // pobieramy info o pokoju zagadek
            Console.WriteLine("Utworzono pokój zagadek");
            var rooms = _queryHandler.Execute(new GetAllRoomsQuery());
            foreach(var room in rooms)
            {
                Console.WriteLine($"Id pokoju: {room.Id}, Nazwa: {room.Name}, Rating: {room.AverageRating}");
            }

            // tworzymy 2 graczy
            _commandHandler.Execute(new CreatePlayerCommand()
            {
                PlayerId = player1Id,
                Name = "Jan Kowalski",
                Email = "jan.kowalski@gmail.com",
            });

            _commandHandler.Execute(new CreatePlayerCommand()
            {
                PlayerId = player2Id,
                Name = "Jan Nowak",
                Email = "janek@poczta.onet.pl",
            });

            // pobieramy info o graczach
            Console.WriteLine("Utworzono dwóch graczy");
            var players = _queryHandler.Execute(new GetAllPlayersQuery());
            foreach (var player in players)
            {
                Console.WriteLine($"Id gracza: {player.Id}, Nazwa: {player.Name}");
            }

            // gracz 1 rozpoczyna wizytę w pokoju (wykupuje 30 minut)
            _commandHandler.Execute(new StartVisitCommand()
            { 
                VisitId = visit1Id,
                StartedAt = new DateTime().AddHours(1).AddMinutes(2),
                RoomId = roomId1, 
                PlayerId = player1Id,
                PlannedDuration = 30
            });

            // pobieramy info o wizytach
            Console.WriteLine("Gracz 1 rozpoczyna wizytę");
            var visits = _queryHandler.Execute(new GetAllVisitsQuery());
            foreach (var visit in visits)
            {
                Console.WriteLine($"Id wizyty: {visit.Id}, Id gracza: {visit.PlayerId}, Rozpoczęcie: {visit.StartedAt}, Zakończenie: {visit.FinishedAt}, Do zapłaty: {visit.Total_Amount}");
            }

            // gracz 2 rozpoczyna wizytę w pokoju (wykupuje 60 minut)
            _commandHandler.Execute(new StartVisitCommand()
            {
                VisitId = visit2Id,
                StartedAt = new DateTime().AddHours(3).AddMinutes(12),
                RoomId = roomId2,
                PlayerId = player2Id,
                PlannedDuration = 60
            });

            // pobieramy info o wizytach
            Console.WriteLine("Gracz 2 rozpoczyna wizytę");
            visits = _queryHandler.Execute(new GetAllVisitsQuery());
            foreach (var visit in visits)
            {
                Console.WriteLine($"Id wizyty: {visit.Id}, Id gracza: {visit.PlayerId}, Rozpoczęcie: {visit.StartedAt}, Zakończenie: {visit.FinishedAt}, Do zapłaty: {visit.Total_Amount}");
            }

            // gracz 2 przedłuża wizytę o 15 minut
            _commandHandler.Execute(new ExtendVisitCommand()
            {
                VisitId = visit2Id,
                AdditionalMinutes = 15
            });

            Console.WriteLine("Gracz 2 przedłuża wizytę o 15 minut");
            visits = _queryHandler.Execute(new GetAllVisitsQuery());
            foreach (var visit in visits)
            {
                Console.WriteLine($"Id wizyty: {visit.Id}, Id gracza: {visit.PlayerId}, Rozpoczęcie: {visit.StartedAt}, Zakończenie: {visit.FinishedAt}, Do zapłaty: {visit.Total_Amount}");
            }

            // gracz 1 kończy wizytę w pokoju
            _commandHandler.Execute(new StopVisitCommand()
            {
                VisitId = visit1Id,
                FinishedAt = new DateTime().AddHours(1).AddMinutes(30)
            });

            // pobieramy info o wizytach
            Console.WriteLine("Gracz 1 kończy wizytę");
            visits = _queryHandler.Execute(new GetAllVisitsQuery());
            foreach (var visit in visits)
            {
                Console.WriteLine($"Id wizyty: {visit.Id}, Id gracza: {visit.PlayerId}, Rozpoczęcie: {visit.StartedAt}, Zakończenie: {visit.FinishedAt}, Do zapłaty: {visit.Total_Amount}");
            }


            // gracz 2 kończy wizytę w pokoju
            _commandHandler.Execute(new StopVisitCommand()
            {
                VisitId = visit2Id,
                FinishedAt = new DateTime().AddHours(4).AddMinutes(15)
            });

            // pobieramy info o wizytach
            Console.WriteLine("Gracz 2 kończy wizytę");
            visits = _queryHandler.Execute(new GetAllVisitsQuery());
            foreach (var visit in visits)
            {
                Console.WriteLine($"Id wizyty: {visit.Id}, Id gracza: {visit.PlayerId}, Rozpoczęcie: {visit.StartedAt}, Zakończenie: {visit.FinishedAt}, Do zapłaty: {visit.Total_Amount}");
            }

            // gracz 1 i 2 komentują wizytę w pokoju
            _commandHandler.Execute(new AddCommentCommand()
            { 
                CommentId = comment1Id,
                CreatedAt = new DateTime().AddHours(1).AddMinutes(35),
                Title = "aqq",
                Text = "ala ma kota",
                Rating = 3,
                PlayerId = player1Id,
                RoomId = roomId1
            });

            _commandHandler.Execute(new AddCommentCommand()
            {
                CommentId = comment2Id,
                CreatedAt = new DateTime().AddHours(4).AddMinutes(40),
                Title = "komentarz",
                Text = "ola ma psa",
                Rating = 5,
                PlayerId = player2Id,
                RoomId = roomId1
            });

            // pobieramy szczegóły pokoju z komentarzami (GetRoomWithCommentsQuery)
            Console.WriteLine("Szczegóły pokoju razem z komentarzami:");
            var roomDetail = _queryHandler.Execute(new GetRoomWithCommentsQuery() { RoomId = roomId1 });
            Console.WriteLine($"Pokój: {roomDetail.Name}, Średni rating: {roomDetail.AverageRating}");
            foreach (var c in roomDetail.Comments)
            {
                Console.WriteLine($"  Id: {c.Id}, Autor: {c.PlayerName} (Id:{c.PlayerId}), Tytuł: {c.Title}, Treść: {c.Text}, Rating: {c.Rating}");
            }

            // lista pokoi (bez komentarzy)
            Console.WriteLine("Lista pokoi (bez komentarzy):");
            rooms = _queryHandler.Execute(new GetAllRoomsQuery());
            foreach (var room in rooms)
            {
                Console.WriteLine($"Id pokoju: {room.Id}, Nazwa: {room.Name}, Średni rating {room.AverageRating}");
            }

            // komentarz 1 zawiera słowo "aqq" — moderator oznacza go jako zablokowany
            // moderacja rzuci wyjątek jeśli tytuł lub treść zawiera zabronione słowo
            try
            {
                _commandHandler.Execute(new ModerateCommentCommand()
                {
                    RoomId = roomId1,
                    CommentId = comment1Id,
                    ForbiddenWords = new List<string> { "aqq", "spam", "reklama" }
                });
                Console.WriteLine($"Komentarz {comment1Id}: moderacja przeszła pomyślnie.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Komentarz {comment1Id}: moderacja ODRZUCIŁA treść — {ex.Message}");

                // komentarz naruszył zasady — usuwamy go z pokoju
                _commandHandler.Execute(new RemoveCommentCommand()
                {
                    RoomId = roomId1,
                    CommentId = comment1Id
                });
                Console.WriteLine($"Komentarz {comment1Id} został usunięty.");
            }

            // komentarz 2 jest poprawny — moderacja przechodzi bez problemu
            try
            {
                _commandHandler.Execute(new ModerateCommentCommand()
                {
                    RoomId = roomId1,
                    CommentId = comment2Id,
                    ForbiddenWords = new List<string> { "aqq", "spam", "reklama" }
                });
                Console.WriteLine($"Komentarz {comment2Id}: moderacja przeszła pomyślnie.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Komentarz {comment2Id}: moderacja ODRZUCIŁA treść — {ex.Message}");
            }

            // stan pokoju po moderacji — widać nowy średni rating (tylko komentarz 2 pozostał)
            Console.WriteLine("Szczegóły pokoju po moderacji:");
            roomDetail = _queryHandler.Execute(new GetRoomWithCommentsQuery() { RoomId = roomId1 });
            Console.WriteLine($"Pokój: {roomDetail.Name}, Średni rating: {roomDetail.AverageRating}");
            foreach (var c in roomDetail.Comments)
            {
                Console.WriteLine($"  Id: {c.Id}, Autor: {c.PlayerName}, Tytuł: {c.Title}, Rating: {c.Rating}");
            }
        }
    }
}

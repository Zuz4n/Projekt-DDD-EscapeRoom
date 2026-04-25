using Dapper;
using DDD.EscapeRoom.Core.ApplicationLayer.Dto;
using DDD.EscapeRoom.Core.ApplicationLayer.Mappers;
using DDD.EscapeRoom.Core.DomainModelLayer.Models;
using DDD.EscapeRoom.Core.InfrastructureLayer.EF;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DDD.EscapeRoom.Core.ApplicationLayer.Queries.Handlers
{
    public class QueryHandler
    {
        private EscapeRoomDbContext _dbContext;
        private Mapper _mapper;

        public QueryHandler(EscapeRoomDbContext context, Mapper mapper)
        {
            _dbContext = context;
            _mapper = mapper;
        }

        public List<PlayerDto> Execute(GetAllPlayersQuery query)
        {
            var players = _dbContext.Players.AsNoTracking().ToList();
            return players.Select(r => this._mapper.Map(r)).ToList();
        }

        
        // Lista pokoi BEZ komentarzy
        public List<RoomDto> Execute(GetAllRoomsQuery query)
        {
            var rooms = _dbContext.Rooms
                .AsNoTracking()
                .ToList();
            return rooms.Select(r => this._mapper.Map(r)).ToList();
        }

        // Pojedynczy pokój BEZ komentarzy
        public RoomDto Execute(GetRoomQuery query)
        {
            Room room = _dbContext.Rooms
                .AsNoTracking()
                .Where(r => r.Id == query.RoomId)
                .FirstOrDefault();

            if (room == null)
                throw new Exception($"Could not find room '{query.RoomId}'");

            return this._mapper.Map(room);
        }

        // Szczegóły pokoju RAZEM z komentarzami.
        public RoomDetailDto Execute(GetRoomWithCommentsQuery query)
        {
            Room room = _dbContext.Rooms
                .AsNoTracking()
                .Include(r => r.Comments)
                .Where(r => r.Id == query.RoomId)
                .FirstOrDefault();

            if (room == null)
                throw new Exception($"Could not find room '{query.RoomId}'");

            return this._mapper.MapDetail(room);
        }

        public PlayerDto Execute(GetPlayerQuery query)
        {
            Player player = _dbContext.Players
                .AsNoTracking()
                .Where(r => r.Id == query.PlayerId)
                .FirstOrDefault();

            if (player == null)
                throw new Exception($"Could not find player '{query.PlayerId}'");

            return this._mapper.Map(player);
        }

        public List<VisitDto> Execute(GetAllVisitsQuery query)
        {
            // dane gracza i pokoju pochodzą ze snapshotów
            string sql =
                $@"SELECT 
                    v.Id, v.StartedAt, v.FinishedAt, v.TotalAmount_Currency, v.TotalAmount_Amount,
                    v.Player_PlayerId AS {nameof(VisitDto.PlayerId)}, 
                    v.Player_Name     AS {nameof(VisitDto.PlayerName)}, 
                    v.Room_RoomId     AS {nameof(VisitDto.RoomId)}, 
                    v.Room_Name       AS {nameof(VisitDto.RoomName)} 
                FROM Visits v";

            var connectionString = _dbContext.Database.GetDbConnection().ConnectionString;
            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                var visitViews = connection.Query<VisitDto>(sql).ToList();
                foreach (var v in visitViews)
                    if (v.FinishedAt.HasValue)
                        v.TimeInMinutes = (int)(v.FinishedAt.Value - v.StartedAt).TotalMinutes;
                return visitViews;
            }
        }

        public VisitDto Execute(GetVisitQuery query)
        {
            string sql =
                $@"SELECT 
                    v.Id, v.StartedAt, v.FinishedAt, v.TotalAmount_Currency, v.TotalAmount_Amount,
                    v.Player_PlayerId AS {nameof(VisitDto.PlayerId)}, 
                    v.Player_Name     AS {nameof(VisitDto.PlayerName)}, 
                    v.Room_RoomId     AS {nameof(VisitDto.RoomId)}, 
                    v.Room_Name       AS {nameof(VisitDto.RoomName)} 
                FROM Visits v WHERE v.Id = @visitId";

            var connectionString = _dbContext.Database.GetDbConnection().ConnectionString;
            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                var visitDto = connection.QueryFirstOrDefault<VisitDto>(sql, new { visitId = query.VisitId });
                if (visitDto == null)
                    throw new Exception($"Could not find visit '{query.VisitId}'");
                if (visitDto.FinishedAt.HasValue)
                    visitDto.TimeInMinutes = (int)(visitDto.FinishedAt.Value - visitDto.StartedAt).TotalMinutes;
                return visitDto;
            }
        }

        public decimal Execute(GetRoomIncomeQuery query)
        {
            string sql = @"SELECT COALESCE(SUM(v.Total_Amount), 0)
                           FROM Visits v
                           WHERE v.Room_RoomId = @roomId AND v.Finished IS NOT NULL";

            var connectionString = _dbContext.Database.GetDbConnection().ConnectionString;
            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                return connection.ExecuteScalar<decimal>(sql, new { roomId = query.RoomId });
            }
        }
    }
}

using System;
using SQLite;

namespace Sudoku.Models
{
    [Table("GameResults")]
    public class GameResults
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int PuzzleId { get; set; }
        public string Difficulty { get; set; } = string.Empty;
        public int TimeSeconds { get; set; }
        public int Errors { get; set; }
        public DateTime DatePlayed { get; set; }
        public bool IsWon { get; set; } = true;

        [Ignore]
        public string FormattedTime =>
            TimeSpan.FromSeconds(TimeSeconds)
                    .ToString(@"hh\:mm\:ss");

        [Ignore]
        public string FormattedDate =>
            DatePlayed.ToString("dd MMM yyyy");

        [Ignore]
        public string Status => IsWon ? "WON" : "LOST";

        [Ignore]
        public string StatusColor =>
            IsWon ? "#A5BA9A" : "#BE8C83";
    }
}
using SQLite;
using Sudoku.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sudoku.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;
        private readonly SemaphoreSlim _initLock = new(1, 1);
        private bool _isInitialized;
        public DatabaseService()
        {
            string databasePath = Path.Combine(FileSystem.AppDataDirectory, "sudoku.db3");
            _database = new SQLiteAsyncConnection(databasePath);
        }
        public async Task InitializeAsync()
        {
            if (_isInitialized)
                return;

            await _initLock.WaitAsync();

            try
            {
                if (_isInitialized)
                    return;

                await _database.CreateTableAsync<SudokuPuzzles>();
                await _database.CreateTableAsync<GameResults>();

                await SeedPuzzlesAsync();

                _isInitialized = true;
            }
            finally
            {
                _initLock.Release();
            }
        }

        private async Task SeedPuzzlesAsync()
        {
            var puzzles = new List<SudokuPuzzles>
            {
        new SudokuPuzzles
        {
            Difficulty = "Easy",
            Puzzle = "859000031340980007627100509400609003506000148270001056180200304730500600060400010",
            Solution = "859762431341985267627134589418659723596327148273841956185296374734518692962473815",
            Status = 0
        },

        new SudokuPuzzles
        {
            Difficulty = "Easy",
            Puzzle = "090700362000549070010020954701008095520100000080050407100037629060005003078296501",
            Solution = "495781362236549178817623954741368295529174836683952417154837629962415783378296541",
            Status = 0
        },

        new SudokuPuzzles
        {
            Difficulty = "Easy",
            Puzzle = "002813074000902813003604052016700528470008006200006709037405000940001007820007090",
            Solution = "592813674764952813183674952316749528479528136258136749637495281945281367821367495",
            Status = 0
        },


        new SudokuPuzzles
        {
            Difficulty = "Medium",
            Puzzle = "701000200003060017020079004040010703062907408079084600000000040200601070530020000",
            Solution = "791345286453862917628179534845216793162937458379584621916753842284691375537428169",
            Status = 0
        },

        new SudokuPuzzles
        {
            Difficulty = "Medium",
            Puzzle = "045060007609032000000000009508200104002001058000000392803027000200040980006380701",
            Solution = "145968237689732415327514869568293174932471658714856392893127546271645983456389721",
            Status = 0
        },

        new SudokuPuzzles
        {
            Difficulty = "Medium",
            Puzzle = "800205007500009040901308560003800100602570039000930600005000204208650000300080000",
            Solution = "834265917526719843971348562493826175682571439157934628765193284248657391319482756",
            Status = 0
        },


        new SudokuPuzzles
        {
            Difficulty = "Hard",
            Puzzle = "500000000009600320000047086000000200207594000000710095170000600008000004000401050",
            Solution = "586123749749685321321947586495368217217594863863712495174859632958236174632471958",
            Status = 0
        },

        new SudokuPuzzles
        {
            Difficulty = "Hard",
            Puzzle = "000000000002700058317000000470010000500640090100800670000026407005070080000100060",
            Solution = "859264713642731958317985246476319825528647391193852674981526437265473189734198562",
            Status = 0
        },

        new SudokuPuzzles
        {
            Difficulty = "Hard",
            Puzzle = "400000010021060803030200400053006000000809000907530000260000001008650000000083000",
            Solution = "476398512521764893839215467153426978642879135987531624265947381318652749794183256",
            Status = 0
        }
    };

            var existingPuzzles = await _database
                .Table<SudokuPuzzles>()
                .ToListAsync();

            var newPuzzles = puzzles
                .Where(p => !existingPuzzles.Any(
                    existing => existing.Puzzle == p.Puzzle))
                .ToList();

            if (newPuzzles.Count > 0)
            {
                await _database.InsertAllAsync(newPuzzles);
            }
        }
        public async Task<Models.SudokuPuzzles?> GetRandomPuzzleAsync(string difficulty)
        {
            await InitializeAsync();
            var puzzles = await _database.Table<Models.SudokuPuzzles>()
                .Where(p=> p.Difficulty == difficulty)
                .ToListAsync();
            if (puzzles.Count == 0)
                return null;
            
            var random = new Random();
            return puzzles[random.Next(puzzles.Count)];
        }
        public async Task UpdatePuzzleStatusAsync(int puzzleId, int status)
        {
            await InitializeAsync();

            var puzzle = await _database
                .FindAsync<SudokuPuzzles>(puzzleId);

            if (puzzle == null)
                return;

            puzzle.Status = status;

            await _database.UpdateAsync(puzzle);
        }

        public async Task<List<GameResults>> GetGameResultsAsync()
        {
            await InitializeAsync();
            return await _database.Table<GameResults>()
                                  .OrderByDescending(x => x.DatePlayed)
                                  .ToListAsync();
        }

        public async Task<int> SaveGameResultAsync(GameResults result)
        {
            await InitializeAsync();
            return await _database.InsertAsync(result);
        }
    }

}

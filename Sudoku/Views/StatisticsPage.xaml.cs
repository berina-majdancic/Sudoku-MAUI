using Sudoku.Models;
using Sudoku.Services;

namespace Sudoku.Views
{
    public partial class StatisticsPage : ContentPage
    {
        private readonly DatabaseService _database;

        public List<GameResults> RecentGames { get; set; } = new();

        public StatisticsPage(DatabaseService database)
        {
            InitializeComponent();

            _database = database;

            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await LoadStatisticsAsync();
        }

        private async Task LoadStatisticsAsync()
        {
            var results = await _database.GetGameResultsAsync();

            var wonGames = results
                .Where(x => x.IsWon)
                .ToList();

            // Overall statistics

            int gamesPlayed = results.Count;
            int gamesWon = wonGames.Count;

            double winRate = gamesPlayed == 0
                ? 0
                : (double)gamesWon / gamesPlayed * 100;

            GamesPlayedLabel.Text = gamesPlayed.ToString();

            GamesWonLabel.Text = gamesWon.ToString();

            WinRateLabel.Text = $"{winRate:F0}%";

            // Time statistics

            BestTimeLabel.Text = wonGames.Count > 0
                ? FormatTime(wonGames.Min(x => x.TimeSeconds))
                : "--:--";

            AverageTimeLabel.Text = wonGames.Count > 0
                ? FormatTime((int)wonGames.Average(x => x.TimeSeconds))
                : "--:--";

            // Total mistakes

            TotalMistakesLabel.Text = results
                .Sum(x => x.Errors)
                .ToString();

            // Performance by difficulty

            UpdateDifficulty(
                results, "Easy",
                EasyProgress, EasyPercentageLabel);

            UpdateDifficulty(
                results, "Medium",
                MediumProgress, MediumPercentageLabel);

            UpdateDifficulty(
                results, "Hard",
                HardProgress, HardPercentageLabel);

            UpdateDifficulty(
                results, "Expert",
                ExpertProgress, ExpertPercentageLabel);

            // Recent games

            RecentGames = results
                .OrderByDescending(x => x.DatePlayed)
                .Take(5)
                .ToList();

            OnPropertyChanged(nameof(RecentGames));
        }

        private void UpdateDifficulty(
            List<GameResults> results,
            string difficulty,
            ProgressBar progressBar,
            Label percentageLabel)
        {
            var games = results
                .Where(x => string.Equals(
                    x.Difficulty,
                    difficulty,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (games.Count == 0)
            {
                progressBar.Progress = 0;
                percentageLabel.Text = "0%";

                return;
            }

            int won = games.Count(x => x.IsWon);

            double progress = (double)won / games.Count;

            progressBar.Progress = progress;

            percentageLabel.Text = $"{progress * 100:F0}%";
        }

        private string FormatTime(int seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);

            return time.TotalHours >= 1
                ? time.ToString(@"hh\:mm\:ss")
                : time.ToString(@"mm\:ss");
        }

        private async void OnBackClicked(
            object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
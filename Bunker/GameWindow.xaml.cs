using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Bunker
{
    public partial class GameWindow : Window
    {
        private List<Player> players;
        private int currentRound = 1;
        private int maxRounds = 3;
        private Random random = new Random();
        private int initialPlayerCount;
        private bool playerEliminatedThisRound = false;
        private int playersNeededForBunker;
        private Catastrophe currentCatastrophe;

        public class PlayerDisplay
        {
            public int PlayerIndex { get; set; }
            public string Name { get; set; }
            public string Profession { get; set; }
            public string GenderAge { get; set; }
            public string Health { get; set; }
            public string Phobia { get; set; }
            public string Hobby { get; set; }
            public string Luggage { get; set; }
            public string Knowledge { get; set; }
            public string StatusText { get; set; }
            public Brush StatusColor { get; set; }
            public string VotesText { get; set; }
            public Brush VotesColor { get; set; }
        }

        public GameWindow(int playerCount, Catastrophe catastrophe)
        {
            InitializeComponent();

            initialPlayerCount = playerCount;
            players = GeneratePlayers(playerCount);
            playersNeededForBunker = playerCount / 2;
            TotalPlayersText.Text = playerCount.ToString();
            currentCatastrophe = catastrophe;

            UpdateUI();
        }

        private int GetVotesToEliminateByCount(int playerCount)
        {
            switch (playerCount)
            {
                case 4:
                case 5:
                    return 3;
                case 6:
                case 7:
                    return 4;
                case 8:
                    return 5;
                default:
                    if (playerCount <= 3)
                        return 2;
                    else if (playerCount == 1)
                        return 1;
                    else
                        return 3;
            }
        }

        private int GetActivePlayersCount()
        {
            int activePlayers = 0;
            int currentVotesToEliminate = GetVotesToEliminateByCount(initialPlayerCount);

            foreach (var player in players)
            {
                if (player.VotesAgainst < currentVotesToEliminate)
                {
                    activePlayers++;
                }
            }
            return activePlayers;
        }

        private bool IsPlayerEliminated(Player player, int votesToEliminate)
        {
            return player.VotesAgainst >= votesToEliminate;
        }

        private List<Player> GeneratePlayers(int count)
        {
            var playerList = new List<Player>();

            var availableProfessions = new List<string>(GameData.Professions);
            var availableHealths = new List<string>(GameData.HealthConditions);
            var availablePhobias = new List<string>(GameData.Phobias);
            var availableHobbies = new List<string>(GameData.Hobbies);
            var availableLuggage = new List<string>(GameData.LuggageItems);
            var availableKnowledge = new List<string>(GameData.Knowledge);
            var availableNames = new List<string>(GameData.Names);


            var availableGenders = new List<string>();
            for (int i = 0; i < count; i++)
            {
                availableGenders.Add(i % 2 == 0 ? "Мужской" : "Женский");
            }
            ShuffleList(availableGenders); 

            ShuffleList(availableProfessions);
            ShuffleList(availableHealths);
            ShuffleList(availablePhobias);
            ShuffleList(availableHobbies);
            ShuffleList(availableLuggage);
            ShuffleList(availableKnowledge);
            ShuffleList(availableNames);

            for (int i = 0; i < count; i++)
            {
                var player = new Player
                {
                    Name = availableNames.Count > 0 ? availableNames[0] : "Игрок " + (i + 1),
                    Profession = availableProfessions.Count > 0 ? availableProfessions[0] : "Неизвестно",
                    Gender = availableGenders[i], 
                    Age = random.Next(18, 65),
                    Health = availableHealths.Count > 0 ? availableHealths[0] : "Не указано",
                    Phobia = availablePhobias.Count > 0 ? availablePhobias[0] : "Нет фобий",
                    Hobby = availableHobbies.Count > 0 ? availableHobbies[0] : "Нет хобби",
                    Luggage = availableLuggage.Count > 0 ? availableLuggage[0] : "Нет багажа",
                    Knowledge = availableKnowledge.Count > 0 ? availableKnowledge[0] : "Нет знаний",
                    IsInBunker = false,
                    VotesAgainst = 0
                };

                if (availableNames.Count > 0) availableNames.RemoveAt(0);
                if (availableProfessions.Count > 0) availableProfessions.RemoveAt(0);
                if (availableHealths.Count > 0) availableHealths.RemoveAt(0);
                if (availablePhobias.Count > 0) availablePhobias.RemoveAt(0);
                if (availableHobbies.Count > 0) availableHobbies.RemoveAt(0);
                if (availableLuggage.Count > 0) availableLuggage.RemoveAt(0);
                if (availableKnowledge.Count > 0) availableKnowledge.RemoveAt(0);

                playerList.Add(player);
            }

            return playerList;
        }

        private void ShuffleList<T>(List<T> list)
        {
            int n = list.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }

        private void UpdateUI()
        {
            int activePlayers = GetActivePlayersCount();
            int currentVotesToEliminate = GetVotesToEliminateByCount(activePlayers);

            int eliminatedPlayers = 0;
            foreach (var player in players)
            {
                if (IsPlayerEliminated(player, currentVotesToEliminate))
                {
                    eliminatedPlayers++;
                }
            }

            PlayersInBunkerText.Text = "0";
            RoundText.Text = currentRound.ToString();

            int playersCanBeSaved = activePlayers / 2;
            PlacesLeftText.Text = $"Активных: {activePlayers} | В бункер: {playersCanBeSaved}";

            EliminatedPlayersText.Text = eliminatedPlayers.ToString();

            var displayList = new List<PlayerDisplay>();

            for (int i = 0; i < players.Count; i++)
            {
                var player = players[i];
                bool isEliminated = IsPlayerEliminated(player, currentVotesToEliminate);

                var display = new PlayerDisplay
                {
                    PlayerIndex = i,
                    Name = player.Name,
                    Profession = "Профессия: " + player.Profession,
                    GenderAge = $"{player.Gender}, {player.Age} лет",
                    Health = "Здоровье: " + player.Health,
                    Phobia = player.Phobia,
                    Hobby = player.Hobby,
                    Luggage = player.Luggage,
                    Knowledge = player.Knowledge,
                    StatusText = isEliminated ? "ВЫГНАН" : "В ИГРЕ",
                    StatusColor = isEliminated ? Brushes.DarkRed : Brushes.DarkGray,
                    VotesText = isEliminated ? "ВЫБЫЛ" : $"Голосов: {player.VotesAgainst}/{currentVotesToEliminate}",
                    VotesColor = isEliminated ? Brushes.Red : (player.VotesAgainst > 0 ? Brushes.Orange : Brushes.White)
                };
                displayList.Add(display);
            }

            PlayersContainer.ItemsSource = displayList;

            CheckIfGameShouldEnd();
        }

        private void CheckIfGameShouldEnd()
        {
            int activePlayers = GetActivePlayersCount();
            int playersCanBeSaved = activePlayers / 2;

            if (currentRound > maxRounds || activePlayers <= playersNeededForBunker)
            {
                EndGame();
            }
        }

        private void VoteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is int playerIndex)
            {
                if (playerIndex >= 0 && playerIndex < players.Count)
                {
                    var player = players[playerIndex];

                    if (playerEliminatedThisRound)
                    {
                        MessageBox.Show("В этом раунде уже выгнан один участник!\nДождитесь следующего раунда.",
                                        "Ограничение",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Warning);
                        return;
                    }

                    int activePlayers = GetActivePlayersCount();
                    int currentVotesToEliminate = GetVotesToEliminateByCount(activePlayers);

                    if (IsPlayerEliminated(player, currentVotesToEliminate))
                    {
                        MessageBox.Show($"{player.Name} уже выбыл из игры!",
                                        "Невозможно",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Warning);
                        return;
                    }

                    player.VotesAgainst++;

                    activePlayers = GetActivePlayersCount();
                    currentVotesToEliminate = GetVotesToEliminateByCount(activePlayers);

                    if (player.VotesAgainst >= currentVotesToEliminate)
                    {
                        playerEliminatedThisRound = true;

                        foreach (var p in players)
                        {
                            if (!IsPlayerEliminated(p, currentVotesToEliminate))
                            {
                                p.VotesAgainst = 0;
                            }
                        }

                        int newActivePlayers = GetActivePlayersCount();
                        int newVotesToEliminate = GetVotesToEliminateByCount(newActivePlayers);

                        MessageBox.Show($"{player.Name} выбывает из игры!\n" +
                                        $"Набрано {player.VotesAgainst} голосов из {currentVotesToEliminate}\n\n" +
                                        $"Теперь активных игроков: {newActivePlayers}\n" +
                                        $"Для выбывания теперь нужно: {newVotesToEliminate} голосов\n\n" +
                                        $"В этом раунде больше нельзя выгонять игроков.",
                                        "Выбывание",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Information);

                        UpdateVoteButtonsState(false);

                        CheckIfGameShouldEnd();
                    }
                    else
                    {
                        int votesNeeded = currentVotesToEliminate - player.VotesAgainst;

                        MessageBox.Show($"Проголосовали против {player.Name}\n" +
                                        $"Голосов против: {player.VotesAgainst}/{currentVotesToEliminate}\n" +
                                        $"Нужно еще {votesNeeded} голосов для выбывания\n" +
                                        $"Активных игроков: {activePlayers}",
                                        "Голосование",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Information);
                    }

                    UpdateUI();
                }
            }
        }

        private void UpdateVoteButtonsState(bool enabled)
        {
            if (PlayersContainer.ItemsSource is IEnumerable<PlayerDisplay> playerDisplays)
            {
                foreach (var player in playerDisplays)
                {

                }
            }

            UpdateUI();
        }

        private void InfoButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is int playerIndex)
            {
                if (playerIndex >= 0 && playerIndex < players.Count)
                {
                    var player = players[playerIndex];
                    int activePlayers = GetActivePlayersCount();
                    int currentVotesToEliminate = GetVotesToEliminateByCount(activePlayers);
                    bool isEliminated = IsPlayerEliminated(player, currentVotesToEliminate);

                    string info = $"🎮 ИГРОК: {player.Name}\n" +
                                  $"───────────────\n" +
                                  $"💼 Профессия: {player.Profession}\n" +
                                  $"⚤ Пол: {player.Gender}\n" +
                                  $"🎂 Возраст: {player.Age} лет\n" +
                                  $"❤ Здоровье: {player.Health}\n" +
                                  $"───────────────\n" +
                                  $"😨 Фобия: {player.Phobia}\n" +
                                  $"🎨 Хобби: {player.Hobby}\n" +
                                  $"🎒 Багаж: {player.Luggage}\n" +
                                  $"📚 Знания: {player.Knowledge}\n" +
                                  $"───────────────\n" +
                                  $"📊 Статус: {(isEliminated ? "❌ ВЫБЫЛ" : "✅ В ИГРЕ")}\n" +
                                  $"🗳 Голосов против: {player.VotesAgainst}/{currentVotesToEliminate}\n" +
                                  $"📝 Для выбывания нужно: {currentVotesToEliminate} голосов\n" +
                                  $"👥 Активных игроков: {activePlayers}\n" +
                                  $"🏠 Нужно для бункера: {playersNeededForBunker}\n" +
                                  $"🎮 Всего игроков было: {initialPlayerCount}";

                    MessageBox.Show(info, "📋 ПОДРОБНАЯ ИНФОРМАЦИЯ", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void CardScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (sender is System.Windows.Controls.ScrollViewer scrollViewer)
            {
                if (e.Delta > 0)
                {
                    scrollViewer.LineUp();
                }
                else
                {
                    scrollViewer.LineDown();
                }
                e.Handled = true;
            }
        }

        private void NextRoundButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentRound >= maxRounds)
            {
                EndGame();
                return;
            }

            currentRound++;

            playerEliminatedThisRound = false;

            int activePlayers = GetActivePlayersCount();
            int currentVotesToEliminate = GetVotesToEliminateByCount(activePlayers);

            foreach (var player in players)
            {
                if (!IsPlayerEliminated(player, currentVotesToEliminate))
                {
                    player.VotesAgainst = 0;
                }
            }

            UpdateUI();

            activePlayers = GetActivePlayersCount();
            currentVotesToEliminate = GetVotesToEliminateByCount(activePlayers);

            MessageBox.Show($"📯 РАУНД {currentRound} НАЧАЛСЯ!\n\n" +
                           $"Голосуйте против самых неподходящих кандидатов.\n" +
                           $"👥 Активных игроков: {activePlayers}\n" +
                           $"🗳 Для выбывания нужно: {currentVotesToEliminate} голосов\n" +
                           $"🏠 Нужно попасть в бункер: {playersNeededForBunker} игроков\n" +
                           $"⚠ В одном раунде можно выгнать только одного участника!",
                            $"РАУНД {currentRound}",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

            UpdateVoteButtonsState(true);
        }

        private void EndGame()
        {
            int activePlayers = GetActivePlayersCount();
            int currentVotesToEliminate = GetVotesToEliminateByCount(activePlayers);

            var activePlayersList = players.Where(p => !IsPlayerEliminated(p, currentVotesToEliminate)).ToList();
            int survivorsCount = Math.Min(activePlayersList.Count / 2, playersNeededForBunker);

            if (activePlayersList.Count <= playersNeededForBunker)
            {
                survivorsCount = activePlayersList.Count;
            }

            var shuffledPlayers = activePlayersList.OrderBy(x => random.Next()).ToList();
            var bunkerPlayers = shuffledPlayers.Take(survivorsCount).ToList();
            var outsidePlayers = shuffledPlayers.Skip(survivorsCount).ToList();

            foreach (var player in bunkerPlayers)
            {
                player.IsInBunker = true;
            }

            string result = $"🏁 ИГРА ОКОНЧЕНА 🏁\n\n";

            if (activePlayersList.Count <= playersNeededForBunker)
            {
                result += $"📋 ПРИЧИНА: Осталось {activePlayersList.Count} игроков - столько, сколько нужно для бункера!\n\n";
            }
            else if (currentRound > maxRounds)
            {
                result += $"📋 ПРИЧИНА: Закончились все раунды\n\n";
            }

            result += $"📊 СТАТИСТИКА:\n" +
                      $"───────────────\n" +
                      $"👥 Всего игроков было: {initialPlayerCount}\n" +
                      $"🏠 Нужно было для бункера: {playersNeededForBunker}\n" +
                      $"💀 Выбыло в процессе: {players.Count(p => IsPlayerEliminated(p, currentVotesToEliminate))}\n" +
                      $"🎮 Осталось в игре: {activePlayersList.Count}\n" +
                      $"🏆 Попадут в бункер: {survivorsCount}\n\n" +
                      $"🎉 В БУНКЕРЕ (спасены):\n";

            foreach (var player in bunkerPlayers)
            {
                result += $"   ✓ {player.Name} ({player.Profession}, {player.Age} лет)\n";
            }

            result += $"\n😔 СНАРУЖИ (не спаслись):\n";
            foreach (var player in outsidePlayers)
            {
                result += $"   ✗ {player.Name} ({player.Profession}, {player.Age} лет)\n";
            }

            result += $"\n💀 ВЫБЫЛИ ДО КОНЦА:\n";
            var eliminatedPlayers = players.Where(p => IsPlayerEliminated(p, currentVotesToEliminate)).ToList();
            if (eliminatedPlayers.Any())
            {
                foreach (var player in eliminatedPlayers)
                {
                    result += $"   ☠ {player.Name} ({player.Profession})\n";
                }
            }
            else
            {
                result += $"   Никто не выбыл досрочно\n";
            }

            MessageBox.Show(result, "🏆 РЕЗУЛЬТАТЫ ИГРЫ", MessageBoxButton.OK, MessageBoxImage.Information);

            FinalUpdateUI(bunkerPlayers, outsidePlayers, currentVotesToEliminate);

            NextRoundButton.Content = "ИГРА ОКОНЧЕНА";
            NextRoundButton.IsEnabled = false;
            NextRoundButton.Background = Brushes.Gray;
            NextRoundButton.Foreground = Brushes.LightGray;
        }

        private void FinalUpdateUI(List<Player> bunkerPlayers, List<Player> outsidePlayers, int currentVotesToEliminate)
        {
            var displayList = new List<PlayerDisplay>();

            for (int i = 0; i < players.Count; i++)
            {
                var player = players[i];
                bool isEliminated = IsPlayerEliminated(player, currentVotesToEliminate);
                bool isInBunker = bunkerPlayers.Contains(player);
                bool isOutside = outsidePlayers.Contains(player) && !isEliminated;

                string statusText;
                Brush statusColor;

                if (isEliminated)
                {
                    statusText = "ВЫГНАН";
                    statusColor = Brushes.DarkRed;
                }
                else if (isInBunker)
                {
                    statusText = "В БУНКЕРЕ";
                    statusColor = Brushes.Green;
                }
                else
                {
                    statusText = "СНАРУЖИ";
                    statusColor = Brushes.Red;
                }

                var display = new PlayerDisplay
                {
                    PlayerIndex = i,
                    Name = player.Name,
                    Profession = "Профессия: " + player.Profession,
                    GenderAge = $"{player.Gender}, {player.Age} лет",
                    Health = "Здоровье: " + player.Health,
                    Phobia = player.Phobia,
                    Hobby = player.Hobby,
                    Luggage = player.Luggage,
                    Knowledge = player.Knowledge,
                    StatusText = statusText,
                    StatusColor = statusColor,
                    VotesText = isEliminated ? "ВЫБЫЛ" : (isInBunker ? "СПАСЕН" : "НЕ СПАСЕН"),
                    VotesColor = isEliminated ? Brushes.Red : (isInBunker ? Brushes.LimeGreen : Brushes.Orange)
                };
                displayList.Add(display);
            }

            PlayersContainer.ItemsSource = displayList;

            PlayersInBunkerText.Text = bunkerPlayers.Count.ToString();
            PlacesLeftText.Text = $"Спасено: {bunkerPlayers.Count} из {playersNeededForBunker}";
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти в главное меню?",
                                         "Подтверждение",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
        }
    }
}
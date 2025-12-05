using System;
using System.Windows;
using System.Windows.Controls;

namespace Bunker
{
    public partial class MainWindow : Window
    {
        private int selectedPlayerCount = 4;
        private Catastrophe selectedCatastrophe;
        private Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            MainMenuPanel.Visibility = Visibility.Collapsed;
            PlayerSelectionPanel.Visibility = Visibility.Visible;
        }

        private void ShowRules_Click(object sender, RoutedEventArgs e)
        {
            RulesPanel.Visibility = Visibility.Visible;
        }

        private void SelectPlayerCount_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string tag)
            {
                if (int.TryParse(tag, out int count) && count >= 4 && count <= 8)
                {
                    selectedPlayerCount = count;
                    SelectedPlayersText.Text = count.ToString();

                    for (int i = 4; i <= 8; i++)
                    {
                        if (button.Parent is Grid grid)
                        {
                            foreach (var child in grid.Children)
                            {
                                if (child is Button btn && btn.Tag is string btnTag && int.TryParse(btnTag, out int btnValue))
                                {
                                    btn.Background = btnValue == count ?
                                        System.Windows.Media.Brushes.Green :
                                        System.Windows.Media.Brushes.DarkGreen;
                                }
                            }
                        }
                    }
                }
            }
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            PlayerSelectionPanel.Visibility = Visibility.Collapsed;
            MainMenuPanel.Visibility = Visibility.Visible;
        }

        private void CloseRules_Click(object sender, RoutedEventArgs e)
        {
            RulesPanel.Visibility = Visibility.Collapsed;
        }

        private void StartGameWithPlayers_Click(object sender, RoutedEventArgs e)
        {
            selectedCatastrophe = Catastrophes.GetRandomCatastrophe(random);
            ShowCatastropheInfo();
        }

        private void ShowCatastropheInfo()
        {
            PlayerSelectionPanel.Visibility = Visibility.Collapsed;

            CatastropheTitle.Text = "КАТАСТРОФА";
            CatastropheName.Text = selectedCatastrophe.Name;
            CatastropheDescription.Text = selectedCatastrophe.Description;
            CatastrophePopulation.Text = selectedCatastrophe.Population;
            CatastropheDuration.Text = selectedCatastrophe.Duration;
            CatastropheArea.Text = selectedCatastrophe.Area;
            CatastropheAdditionalInfo.Text = selectedCatastrophe.AdditionalInfo;

            CatastropheInventory.ItemsSource = selectedCatastrophe.Inventory;

            CatastrophePanel.Visibility = Visibility.Visible;
        }

        private void ContinueAfterCatastrophe_Click(object sender, RoutedEventArgs e)
        {
            GameWindow gameWindow = new GameWindow(selectedPlayerCount, selectedCatastrophe);
            gameWindow.Show();
            this.Close();
        }
    }
}
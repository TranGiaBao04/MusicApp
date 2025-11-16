using System.Windows;
using System.Windows.Controls;
using Group03.MusicPlayerApp.ViewModels;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Views
{
    public partial class InlinePlayQueue : UserControl
    {
        public InlinePlayQueue()
        {
            InitializeComponent();
            Loaded += InlinePlayQueue_Loaded;
        }

        private void InlinePlayQueue_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateEmptyState();
            if (DataContext is PlayerViewModel pvm)
            {
                // Whenever we load, ensure we reflect current queue
                pvm.RefreshQueue();
                pvm.QueueItems.CollectionChanged += (s, ev) => UpdateEmptyState();
            }
        }

        private void UpdateEmptyState()
        {
            if (DataContext is PlayerViewModel pvm)
            {
                EmptyText.Visibility = pvm.QueueItems.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        // Play now - calls PlayerViewModel.PlayQueueItemAsync
        private async void PlayNow_Click(object sender, RoutedEventArgs e)
        {
            if (!(DataContext is PlayerViewModel pvm)) return;

            if (sender is Button btn && btn.DataContext is Song song)
            {
                await pvm.PlayQueueItemAsync(song);
            }
        }

        // Open the ContextMenu for the menu Button and set the menu's DataContext
        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                // Ensure context menu uses the same DataContext as the button (the Song item)
                if (btn.ContextMenu != null)
                {
                    btn.ContextMenu.DataContext = btn.DataContext;
                    btn.ContextMenu.PlacementTarget = btn;
                    btn.ContextMenu.IsOpen = true;
                }
            }
        }
    }
}
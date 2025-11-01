using System;
using System.Windows;

namespace Group03.MusicPlayerApp.Views
{
    public partial class ImportProgressDialog : Window
    {
        public bool IsCancelled { get; private set; }

        public ImportProgressDialog()
        {
            InitializeComponent();
            IsCancelled = false;
        }

        /// <summary>
        /// Cập nhật trạng thái import.
        /// </summary>
        public void UpdateProgress(int current, int total, string currentFile)
        {
            // Phải chạy trên UI thread
            Dispatcher.Invoke(() =>
          {
              double percentage = total > 0 ? (double)current / total * 100 : 0;

              ProgressBar.Value = percentage;
              ProgressTextBlock.Text = $"{current} / {total}";
              CurrentFileTextBlock.Text = currentFile;
              StatusTextBlock.Text = $"Importing {current} of {total} files...";
          });
        }

        /// <summary>
        /// Thêm lỗi vào danh sách.
        /// </summary>
        public void AddError(string errorMessage)
        {
            Dispatcher.Invoke(() =>
          {
              ErrorPanel.Visibility = Visibility.Visible;

              if (!string.IsNullOrEmpty(ErrorListTextBlock.Text))
              {
                  ErrorListTextBlock.Text += Environment.NewLine;
              }
              ErrorListTextBlock.Text += errorMessage;
          });
        }

        /// <summary>
        /// Hoàn thành import (thành công hoặc bị cancel).
        /// </summary>
        public void Complete(bool success, int totalImported)
        {
            Dispatcher.Invoke(() =>
           {
               if (success)
               {
                   StatusTextBlock.Text = $"✅ Completed! Imported {totalImported} songs.";
                   ProgressBar.Value = 100;
               }
               else if (IsCancelled)
               {
                   StatusTextBlock.Text = $"⚠️ Cancelled. Imported {totalImported} songs.";
               }

               // Ẩn Cancel, hiện Close button
               CancelButton.Visibility = Visibility.Collapsed;
               CloseButton.Visibility = Visibility.Visible;
           });
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            IsCancelled = true;
            CancelButton.IsEnabled = false;
            CancelButton.Content = "Cancelling...";
            StatusTextBlock.Text = "Cancelling import...";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

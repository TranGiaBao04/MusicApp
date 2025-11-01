using System.Windows;

namespace Group03.MusicPlayerApp.Helpers
{
    /// <summary>
    /// Helper class ?? hi?n th? dialog/message box th?ng nh?t.
    /// Owner: Team (shared utility)
    /// </summary>
    public static class DialogHelper
    {
        /// <summary>
      /// Hi?n th? error message v?i icon l?i.
        /// </summary>
        public static void ShowError(string message, string title = "L?i")
        {
   MessageBox.Show(
              message,
         title,
  MessageBoxButton.OK,
     MessageBoxImage.Error
       );
        }

        /// <summary>
        /// Hi?n th? warning message.
   /// </summary>
        public static void ShowWarning(string message, string title = "C?nh báo")
        {
            MessageBox.Show(
         message,
    title,
            MessageBoxButton.OK,
                MessageBoxImage.Warning
 );
        }

        /// <summary>
  /// Hi?n th? thông tin.
        /// </summary>
        public static void ShowInfo(string message, string title = "Thông báo")
        {
            MessageBox.Show(
             message,
          title,
         MessageBoxButton.OK,
 MessageBoxImage.Information
);
        }

        /// <summary>
        /// Hi?n th? confirmation dialog v?i Yes/No.
 /// </summary>
        /// <returns>True n?u user ch?n Yes</returns>
        public static bool ShowConfirmation(string message, string title = "Xác nh?n")
      {
    var result = MessageBox.Show(
       message,
         title,
       MessageBoxButton.YesNo,
                MessageBoxImage.Question
     );
          return result == MessageBoxResult.Yes;
     }
    }
}

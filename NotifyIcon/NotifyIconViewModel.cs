using System.Drawing;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ProductionOrderNotification
{
  public partial class NotifyIconViewModel : ObservableObject
  {
    [RelayCommand]
    public void OpenMainWindowView() => OpenMainWindow();

    public static void OpenMainWindow()
    {
      if (App.MainWindow == null)
      {
        //Create new window as not already created;
        App.MainWindow = new MainWindow();
        App.MainWindow.Show();
        App.MainWindow.Activate();
      }
      else
      {
        App.MainWindow.Activate();
      }
    }
  }
}

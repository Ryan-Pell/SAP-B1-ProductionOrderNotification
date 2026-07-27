using H.NotifyIcon;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using ProductionOrderNotification.Entities.Models;
using System.Diagnostics;
using System.Windows;
using ProductionOrderNotification.Context;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace ProductionOrderNotification
{
  public partial class App : Application
  {
    private TaskbarIcon? _notifyIcon;
    private static CancellationTokenSource _cts = new CancellationTokenSource();
    internal static Window? MainWindow { get; set; }
    internal static readonly int NotificationTimeout = 10;

    internal static Context.SAP SAP { get; private set; } = new Context.SAP();

    //Set Global Time for Cache Refresh
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(Convert.ToDouble(ConfigurationManager.AppSettings["pollRate"] ?? "10"));

    public static IEnumerable<ProdOrder> NewProdOrders { get; private set; } = new List<ProdOrder>();

    protected override void OnStartup(StartupEventArgs e)
    {
      base.OnStartup(e);

      //Get Default Schema
      string? schema = null;
      try
      {
        SAP sap = new SAP();
        schema = sap.Database.SqlQueryRaw<string>($"SELECT CURRENT_SCHEMA \"Schema\" FROM DUMMY").ToList().FirstOrDefault();
      }
      catch
      {
        Environment.Exit(0);
        return;
      }


      //Register NotifyIcon
      string schemaName = schema != null ? $" [{schema}]" : "";
      _notifyIcon = (TaskbarIcon)FindResource("NotifyIcon");
      _notifyIcon.ToolTipText = $"Production Order Notification Manager{schemaName}";
      _notifyIcon.ForceCreate();

      //Register NotificationInvoked
      AppNotificationManager.Default.NotificationInvoked += NotificationInvoked;
      AppNotificationManager.Default.Register();

      Task.Run(BackgroundLoop, _cts.Token);
    }

    private void NotificationInvoked(AppNotificationManager sender, AppNotificationActivatedEventArgs args)
    {
      var action = args.Arguments.ContainsKey("action") ? args.Arguments["action"] : "(none)";

      switch(action)
      {
        case "OnViewClick":
          {
            Dispatcher.Invoke(() => { NotifyIconViewModel.OpenMainWindow(); });
            break;
          }
        case "OnCloseWindow": {
            Dispatcher.Invoke(() =>
            {
              if (App.MainWindow != null)
                App.MainWindow.Close();
            });
            break;
          }
        default: 
          {
            Debug.WriteLine("Notification Clicked - No Action");
            break;
          }
      }
    }

    protected override void OnExit(ExitEventArgs e)
    {
      //Unregister NotifiyIcon
      _notifyIcon?.Dispose();
      _cts.Cancel();

      //Unregister NotificationInvoked
      AppNotificationManager.Default.NotificationInvoked -= NotificationInvoked;
      AppNotificationManager.Default.Unregister();

      base.OnExit(e);
    }

    private static async Task BackgroundLoop()
    {
      while(!_cts.IsCancellationRequested)
      {
        if (App.MainWindow == null)
        {
          string prevOrderHash = Helpers.GetMD5Hash(NewProdOrders);

          //Only run the background loop if the main window is not open
          IEnumerable<ProdOrder> orders = ProductionOrders.Get(CacheDuration)
            .Where(x => (new[] { "P", "R" }).Contains(x.Status?.ToUpper()));
          NewProdOrders = orders.ToList();

          string ordersHash = Helpers.GetMD5Hash(orders);

          Debug.WriteLine($"{orders.Count()} wrote to the NewProdOrders");

          if (orders.Count() > 0 && prevOrderHash != ordersHash)
          {
            AppNotification notification = new AppNotificationBuilder()
              .AddArgument("action", "NotificationClick")
              .AddText("New Production Orders Created")
              .AddText($"{orders.Count()} new orders have been created.")
              .AddButton(new AppNotificationButton("View Orders")
                .AddArgument("action", "OnViewClick"))
              .BuildNotification();

            notification.Expiration = DateTimeOffset.Now.AddSeconds(NotificationTimeout);
            AppNotificationManager.Default.Show(notification);
          }
        } 
        else
        {
          //show notification for trying to update but unable to due to form being open
          AppNotification notification = new AppNotificationBuilder()
            .AddText("Production Order Notification Error")
            .AddText($"Updates are paused while the Production Order Notification window is open. Close the window to resume updates.")
            .AddButton(new AppNotificationButton("View Window")
                .AddArgument("action", "OnViewClick"))
            .AddButton(new AppNotificationButton("Close Window")
                .AddArgument("action", "OnCloseWindow"))
            .BuildNotification();

          notification.Expiration = DateTimeOffset.Now.AddSeconds(NotificationTimeout);
          AppNotificationManager.Default.Show(notification);
        }

        //Remove the notification from the notification center
        _ = Task.Run(async () =>
        {
          await Task.Delay(TimeSpan.FromSeconds(NotificationTimeout));
          await AppNotificationManager.Default.RemoveAllAsync();
        });

        await Task.Delay(CacheDuration);
      }
    }
  }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using Sap.EntityFrameworkCore.Hana;
using System.Configuration;

namespace ProductionOrderNotification.Context;

public class SAP : SapDbContext
{
  /// <summary>
  /// Run the following command to scaffold the SAP HANA database context and entities using Entity Framework Core:
  /// dotnet ef dbcontext scaffold --project ProductionOrderNotification.csproj --startup-project ProductionOrderNotification.csproj --configuration Debug "ConnectionString" Sap.EntityFrameworkCore.Hana.v10.0 --data-annotations /*--context SapDbContext --context-dir Context*/ --force --output-dir Entities --schema SCHEMA --table AWOR --table AWO1 --no-pluralize --no-onconfiguring      
  /// </summary>

  public SAP() : base() { }
  public SAP(DbContextOptions<SapDbContext> options) : base(options) { }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    string? connString = ConfigurationManager.ConnectionStrings["HANA"]?.ConnectionString;
    if (connString == null)
    {
      //Send Notification to user that no Connection String has been configured
      AppNotification notification = new AppNotificationBuilder()
        .AddText("Production Order Notificaiton - No Connection String")
        .AddText($"A connection string named \"HANA\" must be configured in the App.config file before the application can run. Please add the connection string and restart the application.")
        .BuildNotification();

      notification.Expiration = DateTimeOffset.Now.AddSeconds(App.NotificationTimeout);
      AppNotificationManager.Default.Show(notification);

      _ = Task.Run(async () =>
      {
        await Task.Delay(TimeSpan.FromSeconds(App.NotificationTimeout));
        await AppNotificationManager.Default.RemoveAllAsync();
      });

      return;

    } else
    {
      optionsBuilder.UseHana(connString);
      base.OnConfiguring(optionsBuilder);
    }
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    //modelBuilder.HasDefaultSchema("AB_PILOT");
    base.OnModelCreating(modelBuilder);
  }

  public override int SaveChanges()
  {
    throw new NotImplementedException("This context is read-only. SaveChanges is not supported.");
  }

  public virtual DbSet<Entities.AWOR> AWOR { get; set; }
  public virtual DbSet<Entities.OWOR> OWOR { get; set; }

}
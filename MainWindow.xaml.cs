using ProductionOrderNotification.Entities.Models;
using System.Collections.ObjectModel;
using System.Windows;

namespace ProductionOrderNotification
{
  public partial class MainWindow : Window
  {
    public MainWindow()
    {
      InitializeComponent();
      this.DataContext = this;

      Orders = new ObservableCollection<ProdOrder>(App.NewProdOrders);
    }

    private void Window_Closed(object sender, EventArgs e)
    {
      //Remove Current Window from App
      App.MainWindow = null;
    }

    public ObservableCollection<ProdOrder> Orders { get; set; }
  }
}
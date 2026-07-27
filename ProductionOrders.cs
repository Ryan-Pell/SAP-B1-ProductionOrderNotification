using ProductionOrderNotification.Context;
using ProductionOrderNotification.Entities.Models;

namespace ProductionOrderNotification
{
  internal class ProductionOrders
  {
    internal static IEnumerable<ProdOrder> Get(TimeSpan ts)
    {
      SAP sap = new SAP();

      DateTime dt = DateTime.Now.Subtract(ts);

      //Return any orders that are still open in the OWOR table, but have been updated since the last time we checked.
      IEnumerable<ProdOrder> orders = sap.OWOR.Where(x => 
        x.CreateDate.Value.Date == dt.Date && 
        x.CreateTs >= int.Parse(dt.ToString("Hmmss")));

      return orders;
    }
  }
}

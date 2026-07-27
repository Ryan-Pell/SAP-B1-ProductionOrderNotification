using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductionOrderNotification.Entities
{
  [PrimaryKey(nameof(DocEntry), nameof(LogInstanc))]
  [Table("OWOR")]
  public class OWOR: Models.ProdOrder
  {

  }
}

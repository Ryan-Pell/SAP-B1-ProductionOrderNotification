using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ProductionOrderNotification.Entities
{
  [PrimaryKey(nameof(DocEntry), nameof(LogInstanc))]
  [Table("AWOR")]
  public class AWOR: Models.ProdOrder
  {

  }
}

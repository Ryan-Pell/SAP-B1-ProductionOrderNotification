using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProductionOrderNotification.Entities.Models;

namespace ProductionOrderNotification.Context;

public partial class SapDbContext : DbContext
{
  public SapDbContext() : base() { }

  public SapDbContext(DbContextOptions<SapDbContext> options) : base(options) { }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    OnModelCreatingPartial(modelBuilder);
  }

  partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

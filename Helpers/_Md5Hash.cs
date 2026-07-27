using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ProductionOrderNotification
{
  public partial class Helpers
  {
    public static string GetMD5Hash<T>(T obj)
    {
      string json = JsonSerializer.Serialize(obj);
      using var md5 = MD5.Create();

      byte[] bytes = Encoding.UTF8.GetBytes(json);
      byte[] hash = md5.ComputeHash(bytes);

      return Convert.ToHexString(hash).ToLowerInvariant();
    }
  }
}

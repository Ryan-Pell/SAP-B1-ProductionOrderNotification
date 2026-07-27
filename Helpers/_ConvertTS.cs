namespace ProductionOrderNotification
{
  public static class DateTimeExtensions
  {
    /// <summary>
    /// Adds a timestamp (from SAP TS) to the given DateTime object.
    /// Interprets time as HHMMSS (e.g. 93000 => 09:30:00)
    /// </summary>
    /// <param name="dt">Given DateTime</param>
    /// <param name="TS">Timestamp from SAP</param>
    /// <returns>DateTime with conveted TS</returns>
    public static DateTime AddTS(this DateTime dt, int TS)
    {
      dt = dt.AddHours(TS / 10000);
      dt = dt.AddMinutes((TS / 100) % 100);
      dt = dt.AddSeconds(TS % 100);

      return dt;
    }
  }
}

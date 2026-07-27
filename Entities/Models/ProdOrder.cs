using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductionOrderNotification.Entities.Models;

//[Table("OWOR")]
public abstract class ProdOrder
{
  [Key]
  [Column(TypeName = "INTEGER")]
  public int DocEntry { get; set; }

  [Column(TypeName = "INTEGER")]
  public int DocNum { get; set; }

  [Column(TypeName = "INTEGER")]
  public int? Series { get; set; }

  [StringLength(50)]
  public string? ItemCode { get; set; }

  [StringLength(1)]
  public string? Status { get; set; }

  [StringLength(1)]
  public string? Type { get; set; }

  [Column(TypeName = "DECIMAL")]
  public decimal? PlannedQty { get; set; }

  [Column(TypeName = "DECIMAL")]
  public decimal? CmpltQty { get; set; }

  [Column(TypeName = "DECIMAL")]
  public decimal? RjctQty { get; set; }

  public DateTime? PostDate { get; set; }

  public DateTime? DueDate { get; set; }

  [Column(TypeName = "INTEGER")]
  public int? OriginAbs { get; set; }

  [Column(TypeName = "INTEGER")]
  public int? OriginNum { get; set; }

  [StringLength(1)]
  public string? OriginType { get; set; }

  public short? UserSign { get; set; }

  [StringLength(254)]
  public string? Comments { get; set; }

  public DateTime? CloseDate { get; set; }

  public DateTime? RlsDate { get; set; }

  [StringLength(15)]
  public string? CardCode { get; set; }

  [StringLength(8)]
  public string? Warehouse { get; set; }

  [StringLength(100)]
  public string? Uom { get; set; }

  [Column(TypeName = "INTEGER")]
  public int? LineDirty { get; set; }

  [StringLength(254)]
  public string? JrnlMemo { get; set; }

  [Column(TypeName = "INTEGER")]
  public int? TransId { get; set; }

  public DateTime? CreateDate { get; set; }

  [StringLength(1)]
  public string? Printed { get; set; }

  [StringLength(8)]
  public string? OcrCode { get; set; }

  [Column("PIndicator")]
  [StringLength(10)]
  public string Pindicator { get; set; } = null!;

  [StringLength(8)]
  public string? OcrCode2 { get; set; }

  [StringLength(8)]
  public string? OcrCode3 { get; set; }

  [StringLength(8)]
  public string? OcrCode4 { get; set; }

  [StringLength(8)]
  public string? OcrCode5 { get; set; }

  public short? SeqCode { get; set; }

  [Column(TypeName = "INTEGER")]
  public int? Serial { get; set; }

  [StringLength(3)]
  public string? SeriesStr { get; set; }

  [StringLength(3)]
  public string? SubStr { get; set; }

  [Column(TypeName = "INTEGER")]
  public int LogInstanc { get; set; } = 0;

  public short? UserSign2 { get; set; }

  public DateTime? UpdateDate { get; set; }

  [StringLength(20)]
  public string? Project { get; set; }

  [StringLength(254)]
  public string? SupplCode { get; set; }

  [Column(TypeName = "INTEGER")]
  public int? UomEntry { get; set; }

  [StringLength(254)]
  public string? PickRmrk { get; set; }

  public DateTime? SysCloseDt { get; set; }

  public short? SysCloseTm { get; set; }

  [StringLength(13)]
  public string? CloseVerNm { get; set; }

  public DateTime? StartDate { get; set; }

  [StringLength(20)]
  public string? ObjType { get; set; }

  [StringLength(200)]
  public string? ProdName { get; set; }

  public short? Priority { get; set; }

  [StringLength(1)]
  public string? RouDatCalc { get; set; }

  [StringLength(1)]
  public string? UpdAlloc { get; set; }

  [Column("CreateTS", TypeName = "INTEGER")]
  public int? CreateTs { get; set; }

  [Column("UpdateTS", TypeName = "INTEGER")]
  public int? UpdateTs { get; set; }

  [StringLength(13)]
  public string? VersionNum { get; set; }

  [StringLength(1)]
  public string? DataSource { get; set; }

  [Column("SAPPassprt", TypeName = "NCLOB")]
  public string? Sappassprt { get; set; }

  [Column(TypeName = "INTEGER")]
  public int? AtcEntry { get; set; }

  [Column(TypeName = "NCLOB")]
  public string? Attachment { get; set; }

  [StringLength(1)]
  public string? AsChild { get; set; }

  [StringLength(20)]
  public string? LinkToObj { get; set; }

  [StringLength(1)]
  public string? ProcItms { get; set; }

  [StringLength(1)]
  public string? ReopOriDoc { get; set; }

  [Column("U_FLN_OriginalEnt", TypeName = "INTEGER")]
  public int? UFlnOriginalEnt { get; set; }

  [Column("U_FLN_OriginalNum", TypeName = "INTEGER")]
  public int? UFlnOriginalNum { get; set; }

  [Column("U_FLN_OriginalLine", TypeName = "INTEGER")]
  public int? UFlnOriginalLine { get; set; }

  [Column("U_FLN_ParentEnt", TypeName = "INTEGER")]
  public int? UFlnParentEnt { get; set; }

  [Column("U_FLN_ParentNum", TypeName = "INTEGER")]
  public int? UFlnParentNum { get; set; }

  [Column("U_FLN_ParentLine", TypeName = "INTEGER")]
  public int? UFlnParentLine { get; set; }

  [Column("U_FLN_BPA_TaskId", TypeName = "INTEGER")]
  public int? UFlnBpaTaskId { get; set; }

  [Column("U_FLN_BPA_Date")]
  public DateTime? UFlnBpaDate { get; set; }

  [Column("U_FLN_BPA_Time")]
  public short? UFlnBpaTime { get; set; }

  [Column("U_FLN_ProdOrderType")]
  [StringLength(50)]
  public string? UFlnProdOrderType { get; set; }

  [Column("U_FLN_PdOType")]
  [StringLength(1)]
  public string? UFlnPdOtype { get; set; }

  [Column("U_FLN_Level", TypeName = "INTEGER")]
  public int? UFlnLevel { get; set; }

  [Column("U_AB_ErrorRemark", TypeName = "NCLOB")]
  public string? UAbErrorRemark { get; set; }

  [Column("U_AB_ErrorOtherNotes")]
  [StringLength(254)]
  public string? UAbErrorOtherNotes { get; set; }

  [Column("U_AB_ErrorType")]
  [StringLength(254)]
  public string? UAbErrorType { get; set; }


  [NotMapped]
  public DateTime? Updated
  {
    get
    {
      DateTime? date = this.UpdateDate;
      int time = this.UpdateTs ?? 0;

      if (date.HasValue)
        date = date.Value.AddTS(time);

      return date;
    }
  }

  [NotMapped]
  public DateTime? Created
  {
    get
    {
      DateTime? date = this.CreateDate;
      int time = this.CreateTs ?? 0;
      if (date.HasValue)
        date = date.Value.AddTS(time);
      return date;
    }
  }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ProductionOrderNotification.Entities.Models;

[PrimaryKey("DocEntry", "LineNum", "LogInstanc")]
[Table("AWO1")]
public partial class Awo1
{
    [Key]
    [Column(TypeName = "INTEGER")]
    public int DocEntry { get; set; }

    [Key]
    [Column(TypeName = "INTEGER")]
    public int LineNum { get; set; }

    [StringLength(50)]
    public string? ItemCode { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? BaseQty { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? PlannedQty { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? IssuedQty { get; set; }

    [StringLength(1)]
    public string? IssueType { get; set; }

    [Column("wareHouse")]
    [StringLength(8)]
    public string? WareHouse { get; set; }

    [Column(TypeName = "INTEGER")]
    public int VisOrder { get; set; }

    [StringLength(15)]
    public string? WipActCode { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? CompTotal { get; set; }

    [StringLength(8)]
    public string? OcrCode { get; set; }

    [StringLength(8)]
    public string? OcrCode2 { get; set; }

    [StringLength(8)]
    public string? OcrCode3 { get; set; }

    [StringLength(8)]
    public string? OcrCode4 { get; set; }

    [StringLength(8)]
    public string? OcrCode5 { get; set; }

    [Column(TypeName = "INTEGER")]
    public int? LocCode { get; set; }

    [Key]
    [Column(TypeName = "INTEGER")]
    public int LogInstanc { get; set; }

    [StringLength(20)]
    public string? Project { get; set; }

    [Column(TypeName = "INTEGER")]
    public int? UomEntry { get; set; }

    [StringLength(20)]
    public string? UomCode { get; set; }

    [Column(TypeName = "INTEGER")]
    public int? ItemType { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? AdditQty { get; set; }

    [Column(TypeName = "NCLOB")]
    public string? LineText { get; set; }

    [StringLength(1)]
    public string? PickStatus { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? PickQty { get; set; }

    [Column(TypeName = "INTEGER")]
    public int? PickIdNo { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? ReleaseQty { get; set; }

    [StringLength(1)]
    public string? ResAlloc { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    [Column(TypeName = "INTEGER")]
    public int? StageId { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? BaseQtyNum { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? BaseQtyDen { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? ReqDays { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? RtCalcProp { get; set; }

    [StringLength(1)]
    public string? Status { get; set; }

    [StringLength(200)]
    public string? ItemName { get; set; }

    [StringLength(1)]
    public string? AlwProcDoc { get; set; }

    [Column(TypeName = "INTEGER")]
    public int? PoDocType { get; set; }

    [Column(TypeName = "INTEGER")]
    public int? PoDocNum { get; set; }

    [Column(TypeName = "INTEGER")]
    public int? PoDocEntry { get; set; }

    [Column(TypeName = "INTEGER")]
    public int? PoLineNum { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? PoQuantity { get; set; }

    [Column("PPTaxExRe")]
    [StringLength(2)]
    public string? PptaxExRe { get; set; }

    [Column(TypeName = "DECIMAL")]
    public decimal? PlPaWght { get; set; }

    [Column("U_FLN_ChildPdONum", TypeName = "INTEGER")]
    public int? UFlnChildPdOnum { get; set; }

    [Column("U_Parallel")]
    [StringLength(1)]
    public string? UParallel { get; set; }

    [Column("U_FLN_SubConCardCode")]
    [StringLength(15)]
    public string? UFlnSubConCardCode { get; set; }

    [Column("U_FLN_SubConPO", TypeName = "INTEGER")]
    public int? UFlnSubConPo { get; set; }

    [Column("U_FLN_Level", TypeName = "INTEGER")]
    public int? UFlnLevel { get; set; }

    [Column("U_FLN_ProdNotes")]
    [StringLength(254)]
    public string? UFlnProdNotes { get; set; }
}

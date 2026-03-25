using System.ComponentModel.DataAnnotations;

public class ChuyenBay
{
    [Key]
    public int MaChuyenBay { get; set; }

    public string MaSanBayDi { get; set; }
    public string MaSanBayDen { get; set; }

    public DateTime NgayGioKhoiHanh { get; set; }

    public decimal GiaVe { get; set; }

    public int SoGheTrong { get; set; }
}
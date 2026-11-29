
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _31241024413_NguyenPhuongVy.Models;

public class HoaDon
{
    public HoaDon()
    {
        ChiTietHoaDons = new List<ChiTietHoaDon>();
    }

    [Key]
    public int MaHoaDon { get; set; }

    public IList<ChiTietHoaDon> ChiTietHoaDons { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TongTien { get; set; }

    public DateTime NgayLap { get; set; }

    // ID tài khoản Identity đã đặt đơn
    public string UserId { get; set; }

    // Liên kết thông tin giao hàng
    public int? ShippingDetailId { get; set; }

    [ForeignKey(nameof(ShippingDetailId))]
    public virtual ShippingDetail ShippingDetail { get; set; }

    // Giữ lại trường cũ để không làm mất cấu trúc hiện tại
    public int? MaKhachHang { get; set; }
}

using System.Collections.Generic;
using System.Linq;

namespace webcuanen.Models
{
    public class GioHangItem
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string HinhAnh { get; set; }
        public string DonVi { get; set; }
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien => DonGia * SoLuong;
    }

    public class GioHang
    {
        public List<GioHangItem> Items { get; set; } = new List<GioHangItem>();

        public void Them(SanPham sp, int soLuong)
        {
            var item = Items.FirstOrDefault(x => x.MaSP == sp.MaSP);
            if (item == null)
            {
                Items.Add(new GioHangItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    HinhAnh = sp.HinhAnh,
                    DonVi = sp.DonVi,
                    DonGia = sp.DonGia,
                    SoLuong = soLuong
                });
            }
            else
            {
                item.SoLuong += soLuong;
            }
        }

        public void CapNhat(int maSP, int soLuong)
        {
            var item = Items.FirstOrDefault(x => x.MaSP == maSP);
            if (item != null)
            {
                if (soLuong <= 0) Items.Remove(item);
                else item.SoLuong = soLuong;
            }
        }

        public void Xoa(int maSP)
        {
            var item = Items.FirstOrDefault(x => x.MaSP == maSP);
            if (item != null) Items.Remove(item);
        }

        public void XoaTatCa() => Items.Clear();

        public int TongSoLuong => Items.Sum(x => x.SoLuong);

        public decimal TongTien => Items.Sum(x => x.ThanhTien);
    }
}

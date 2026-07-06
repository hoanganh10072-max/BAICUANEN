using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace webcuanen.Models
{
    public class ChiTietDonHang
    {
        public int MaDH { get; set; }
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string HinhAnh { get; set; }
        public string DonVi { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;

        public static List<ChiTietDonHang> GetByDonHang(int maDH)
        {
            var list = new List<ChiTietDonHang>();
            var dt = DbHelper.ExecuteQuery(
                @"SELECT ct.MaDH, ct.MaSP, sp.TenSP, sp.HinhAnh, sp.DonVi, ct.SoLuong, ct.DonGia
                  FROM ChiTietDonHang ct INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
                  WHERE ct.MaDH=@id",
                new SqlParameter("@id", maDH));
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new ChiTietDonHang
                {
                    MaDH = (int)r["MaDH"],
                    MaSP = (int)r["MaSP"],
                    TenSP = r["TenSP"].ToString(),
                    HinhAnh = r["HinhAnh"] == DBNull.Value ? "" : r["HinhAnh"].ToString(),
                    DonVi = r["DonVi"] == DBNull.Value ? "" : r["DonVi"].ToString(),
                    SoLuong = Convert.ToInt32(r["SoLuong"]),
                    DonGia = Convert.ToDecimal(r["DonGia"])
                });
            }
            return list;
        }
    }
}

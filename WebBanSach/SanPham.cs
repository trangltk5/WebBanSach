using System;
using System.Collections.Generic;

namespace WebBanSach
{
    

    [Serializable]
    public class SanPham
    {
        // ===== THUỘC TÍNH CƠ BẢN VÀ MARKETING =====
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public double GiaCu { get; set; }
        public double GiaMoi { get; set; }
        public string MoTaNgan { get; set; }
        public string HinhAnh { get; set; }
        public List<string> AnhPhu { get; set; }
        public string MoTaChiTiet { get; set; }
        public string TacGia { get; set; }
        public string NXB { get; set; }

        // ===== ✅ THUỘC TÍNH QUẢN LÝ (ĐÃ THÊM) =====
        public string DanhMuc { get; set; }
        public int SoLuong { get; set; }
        public string NgayThem { get; set; }
        public string TrangThai { get; set; }

        // ===== HÀM KHỞI TẠO ĐẦY ĐỦ (14 arguments) =====
        public SanPham(int maSP, string tenSP, double giaCu, double giaMoi,
                       string moTaNgan, string hinhAnh, List<string> anhPhu,
                       string moTaChiTiet, string tacGia, string nxb,
                       string danhMuc, int soLuong, string ngayThem, string trangThai)
        {
            MaSP = maSP;
            TenSP = tenSP;
            GiaCu = giaCu;
            GiaMoi = giaMoi;
            MoTaNgan = moTaNgan;
            HinhAnh = hinhAnh;
            AnhPhu = anhPhu ?? new List<string>();
            MoTaChiTiet = moTaChiTiet;
            TacGia = tacGia;
            NXB = nxb;

            DanhMuc = danhMuc;
            SoLuong = soLuong;
            NgayThem = ngayThem;
            TrangThai = trangThai;
        }

        // ===== THUỘC TÍNH HIỂN THỊ (Giữ nguyên) =====
        public string GiaMoiHienThi => string.Format("{0:N0} VNĐ", GiaMoi);
        public string GiaCuHienThi => string.Format("{0:N0} VNĐ", GiaCu);
    }
}
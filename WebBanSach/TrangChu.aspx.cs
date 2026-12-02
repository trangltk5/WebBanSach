using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web; // Thêm thư viện này để dùng HttpUtility

namespace WebBanSach
{
    public partial class TrangChu : Page
    {
        // Khai báo các Repeater
        protected Repeater rptSachNoiBat;
        protected Repeater rptSachKhuyenMai;
        protected Repeater rptSachThieuNhi;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThiDanhSachSanPham();
            }
        }

        private void HienThiDanhSachSanPham()
        {
            var sanPhamList = Application["SanPhamList"] as List<SanPham>;
            if (sanPhamList == null || sanPhamList.Count == 0) return;

            var sachNoiBat = sanPhamList.Where(p => p.MaSP >= 1 && p.MaSP <= 10).ToList();
            rptSachNoiBat.DataSource = sachNoiBat;
            rptSachNoiBat.DataBind();

            var sachKhuyenMai = sanPhamList.Where(p => p.GiaCu > 0).ToList();
            rptSachKhuyenMai.DataSource = sachKhuyenMai;
            rptSachKhuyenMai.DataBind();

            var sachThieuNhi = sanPhamList.Where(p => p.MaSP >= 21).ToList();
            rptSachThieuNhi.DataSource = sachThieuNhi;
            rptSachThieuNhi.DataBind();
        }

        protected void rptSach_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ThemGioHang")
            {
                // BƯỚC 1: KIỂM TRA ĐĂNG NHẬP
                if (Session["CurrentUser"] == null)
                {
                    // Nếu CHƯA đăng nhập, chuyển đến trang Đăng nhập
                    Response.Redirect("TrangDangNhap.aspx?ReturnUrl=GioHang.aspx");
                    return;
                }

                // BƯỚC 2: (NẾU ĐÃ ĐĂNG NHẬP) THÊM VÀO GIỎ HÀNG
                int maSP = Convert.ToInt32(e.CommandArgument);
                DataTable dtGioHang = Session["GioHang"] as DataTable;
                if (dtGioHang == null)
                {
                    dtGioHang = CreateCartTable();
                }

                var sanPhamList = Application["SanPhamList"] as List<SanPham>;
                if (sanPhamList == null) return;

                SanPham sp = sanPhamList.FirstOrDefault(p => p.MaSP == maSP);
                if (sp == null) return;

                DataRow row = dtGioHang.AsEnumerable().FirstOrDefault(r => r["MaSP"].ToString() == maSP.ToString());

                if (row != null)
                {
                    int soLuong = Convert.ToInt32(row["SoLuong"]) + 1;
                    row["SoLuong"] = soLuong;
                }
                else
                {
                    DataRow newRow = dtGioHang.NewRow();
                    newRow["MaSP"] = sp.MaSP;
                    newRow["TenSP"] = sp.TenSP;
                    newRow["HinhAnh"] = sp.HinhAnh;
                    newRow["Gia"] = sp.GiaMoi;
                    newRow["SoLuong"] = 1;
                    dtGioHang.Rows.Add(newRow);
                }

                Session["GioHang"] = dtGioHang;

                // BƯỚC 3: CHUYỂN HƯỚNG ĐẾN GIỎ HÀNG
                Response.Redirect("GioHang.aspx");
            }
        }

        private DataTable CreateCartTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaSP", typeof(int));
            dt.Columns.Add("TenSP", typeof(string));
            dt.Columns.Add("HinhAnh", typeof(string));
            dt.Columns.Add("Gia", typeof(decimal));
            dt.Columns.Add("SoLuong", typeof(int));
            dt.Columns.Add("ThanhTien", typeof(decimal), "Gia * SoLuong");
            return dt;
        }
    }
}
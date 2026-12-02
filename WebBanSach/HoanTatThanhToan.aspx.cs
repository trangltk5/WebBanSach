using System;
using System.Web.UI.WebControls; // Thêm thư viện này

namespace WebBanSach
{
    public partial class HoanTatThanhToan : System.Web.UI.Page
    {
        // Khai báo các control
        protected Label lblMaDonHang;
        protected Label lblNguoiMua;
        protected Label lblNgayDat;
        protected Label lblTongSP;
        protected Label lblTamTinh;
        protected Label lblVanChuyen;
        protected Label lblTongTien;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Kiểm tra xem có thông tin đơn hàng không
                if (Session["MaDonHang"] == null)
                {
                    // Nếu không có, về trang chủ (tránh lỗi F5)
                    Response.Redirect("TrangChu.aspx");
                    return;
                }

                // Lấy thông tin từ Session
                string maDonHang = Session["MaDonHang"].ToString();
                string nguoiMua = Session["NguoiMua"].ToString();
                DateTime ngayDat = DateTime.Now; // Lấy ngày giờ hiện tại
                int tongSP = Convert.ToInt32(Session["TongSP"] ?? 0);
                decimal tamTinh = Convert.ToDecimal(Session["TamTinh"] ?? 0);
                decimal phiVC = Convert.ToDecimal(Session["PhiVanChuyen"] ?? 0);

                // === SỬA LOGIC: Đọc Tổng Tiền đã tính, không cộng lại ===
                decimal tongTien = Convert.ToDecimal(Session["TongTien"] ?? 0);

                // Gán dữ liệu lên các Label
                lblMaDonHang.Text = maDonHang;
                lblNguoiMua.Text = nguoiMua;
                lblNgayDat.Text = ngayDat.ToString("dd/MM/yyyy");
                lblTongSP.Text = tongSP.ToString();
                lblTamTinh.Text = tamTinh.ToString("N0") + "đ";

                // Thêm logic hiển thị "Miễn phí"
                lblVanChuyen.Text = (phiVC == 0) ? "Miễn phí" : phiVC.ToString("N0") + "đ";

                lblTongTien.Text = tongTien.ToString("N0") + "đ";

                // Xóa Session sau khi đã hiển thị
                Session.Remove("MaDonHang");
                Session.Remove("NguoiMua");
                Session.Remove("TongSP");
                Session.Remove("TamTinh");
                Session.Remove("PhiVanChuyen");
                Session.Remove("TongTien");
                // (Session["GioHang"] đã bị xóa ở trang ThanhToan)
            }
        }
    }
}
using System;
using System.Data; // Thêm thư viện này
using System.Linq; // Thêm thư viện này
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebBanSach
{
    public partial class ThanhToan : System.Web.UI.Page
    {
        // Khai báo các control (để đảm bảo file C# nhận diện được)
        protected TextBox txtName;
        protected TextBox txtPhone;
        protected TextBox txtAddress;
        protected Label lblThongBaoLoi;
        protected Repeater rptDonHang;
        protected Label lblTamTinh;
        protected Label lblPhiVanChuyen; // Thêm Label Phí
        protected Label lblTongTien;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra đăng nhập (quan trọng)
            if (Session["CurrentUser"] == null)
            {
                Response.Redirect("TrangDangNhap.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.Url.AbsolutePath));
                return;
            }

            if (!IsPostBack)
            {
                HienThiDonHang();
            }
        }

        private void HienThiDonHang()
        {
            // SỬA 1: Đọc giỏ hàng từ DataTable
            DataTable dt = Session["GioHang"] as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                // Nếu giỏ hàng trống, chuyển về trang giỏ hàng
                Response.Redirect("GioHang.aspx");
                return;
            }

            // Đổ dữ liệu vào repeater
            rptDonHang.DataSource = dt;
            rptDonHang.DataBind();

            // SỬA 2: Tính toán từ DataTable
            decimal tamTinh = dt.AsEnumerable().Sum(row => Convert.ToDecimal(row["ThanhTien"]));
            decimal phiVanChuyen = tamTinh > 500000 ? 0 : 30000; // Miễn phí ship nếu > 500k
            decimal tongTien = tamTinh + phiVanChuyen;

            // Gán vào label (ràng buộc dữ liệu)
            lblTamTinh.Text = tamTinh.ToString("N0") + "đ";
            lblPhiVanChuyen.Text = phiVanChuyen == 0 ? "Miễn phí" : phiVanChuyen.ToString("N0") + "đ";
            lblTongTien.Text = tongTien.ToString("N0") + "đ";
        }

        protected void btnThanhToan_Click(object sender, EventArgs e)
        {
            // Kiểm tra ràng buộc thông tin giao hàng
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                lblThongBaoLoi.Text = "Vui lòng nhập đầy đủ thông tin giao hàng trước khi hoàn tất đơn hàng!";
                lblThongBaoLoi.Visible = true;
                return;
            }

            // SỬA 3: Đọc lại giỏ hàng từ DataTable
            DataTable dt = Session["GioHang"] as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                Response.Redirect("GioHang.aspx");
                return;
            }

            // SỬA 4: Tính toán lại tổng tiền từ DataTable
            decimal tamTinh = dt.AsEnumerable().Sum(row => Convert.ToDecimal(row["ThanhTien"]));
            decimal phiVanChuyen = tamTinh > 500000 ? 0 : 30000;
            decimal tongTien = tamTinh + phiVanChuyen;
            int tongSP = dt.AsEnumerable().Sum(row => row.Field<int>("SoLuong"));

            // Lưu thông tin đơn hàng sang Session để hiển thị ở trang HoanTatThanhToan
            Session["MaDonHang"] = "#HD" + DateTime.Now.Ticks.ToString().Substring(10);
            Session["NguoiMua"] = txtName.Text;
            Session["TongSP"] = tongSP;
            Session["TamTinh"] = tamTinh;
            Session["PhiVanChuyen"] = phiVanChuyen;
            Session["TongTien"] = tongTien;

            // Xóa giỏ hàng cũ sau khi đã đặt hàng
            Session["GioHang"] = null;

            Response.Redirect("HoanTatThanhToan.aspx");
        }
    }
}
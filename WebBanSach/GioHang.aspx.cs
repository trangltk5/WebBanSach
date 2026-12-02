using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web; // Thêm thư viện này để dùng HttpUtility

namespace WebBanSach
{
    public partial class GioHang : System.Web.UI.Page
    {
        // Khai báo control div để ẩn/hiện
        protected global::System.Web.UI.HtmlControls.HtmlGenericControl divTotalSection;

        protected void Page_Load(object sender, EventArgs e)
        {
            // KIỂM TRA ĐĂNG NHẬP KHI TẢI TRANG
            if (Session["CurrentUser"] == null)
            {
                // Chuyển đến trang đăng nhập.
                Response.Redirect("TrangDangNhap.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.Url.AbsolutePath));
                return; // Dừng thực thi code
            }

            if (!IsPostBack)
            {
                LoadGioHangData();
            }
        }

        private void LoadGioHangData()
        {
            DataTable dt = Session["GioHang"] as DataTable;

            if (dt != null && dt.Rows.Count > 0)
            {
                gvGioHang.DataSource = dt;
                gvGioHang.DataBind();

                decimal tongCong = dt.AsEnumerable().Sum(row => Convert.ToDecimal(row["ThanhTien"]));
                lblTongCong.Text = $"Tổng cộng: {tongCong:N0}₫";

                lblMessage.Text = "";
                gvGioHang.Visible = true;
                divTotalSection.Visible = true;
                btnQuayVeTrangChu.Visible = false;
            }
            else
            {
                lblMessage.Text = "🛒 Giỏ hàng của bạn đang trống.";
                gvGioHang.Visible = false;
                divTotalSection.Visible = false;
                btnQuayVeTrangChu.Visible = true;
            }
        }

        protected void btnQuayVeTrangChu_Click(object sender, EventArgs e)
        {
            Response.Redirect("TrangChu.aspx");
        }

        protected void btnThanhToan_Click(object sender, EventArgs e)
        {
            DataTable gioHang = Session["GioHang"] as DataTable;

            if (gioHang == null || gioHang.Rows.Count == 0)
            {
                lblMessage.Text = "⚠️ Giỏ hàng trống, không thể thanh toán.";
                return;
            }

            Response.Redirect("ThanhToan.aspx");
        }

        protected void gvGioHang_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string maSP = e.CommandArgument.ToString();
            DataTable gioHang = Session["GioHang"] as DataTable;
            if (gioHang == null) return;

            DataRow row = gioHang.AsEnumerable().FirstOrDefault(r => r["MaSP"].ToString() == maSP);
            if (row == null) return;

            if (e.CommandName == "Xoa")
            {
                gioHang.Rows.Remove(row);
            }
            else if (e.CommandName == "Cong")
            {
                int soLuong = Convert.ToInt32(row["SoLuong"]) + 1;
                row["SoLuong"] = soLuong;
            }
            else if (e.CommandName == "Tru")
            {
                int soLuong = Convert.ToInt32(row["SoLuong"]);
                if (soLuong > 1)
                {
                    soLuong--;
                    row["SoLuong"] = soLuong;
                }
                else
                {
                    row["SoLuong"] = 1;
                }
            }

            Session["GioHang"] = gioHang;
            LoadGioHangData();
        }

        // Hàm này không còn được dùng, bạn có thể xóa đi
        protected void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            // (Trống)
        }
    }
}
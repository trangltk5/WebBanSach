using System;
using System.Collections.Generic; // Cần cho List<T>
using System.Linq; // Cần cho .FirstOrDefault()
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebBanSach; // ✅ Đảm bảo bạn đã using namespace chứa class User

namespace WebBanSach
{
    public partial class TrangDangNhap : System.Web.UI.Page
    {
        // Khai báo các control (Giống code của bạn)
        protected TextBox txtTenDangNhap;
        protected TextBox txtMatKhau;
        protected HiddenField hdnReturnUrl;

        // ✅ Property để truy cập UserList
        private List<User> UserList => Application["UserList"] as List<User>;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Kiểm tra nếu đã đăng nhập thì về trang chủ
                if (Session["CurrentUser"] != null)
                {
                    Response.Redirect("TrangChu.aspx");
                    return; // Thêm return để dừng xử lý
                }

                // LƯU RETURNURL VÀO HIDDENFIELD
                // (Hãy chắc chắn bạn có control <asp:HiddenField ID="hdnReturnUrl" ... /> trong file .aspx)
                if (Request.QueryString["ReturnUrl"] != null && hdnReturnUrl != null)
                {
                    hdnReturnUrl.Value = Request.QueryString["ReturnUrl"];
                }
            }
        }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                ShowLoginError("Tên đăng nhập và mật khẩu không được để trống!");
                return;
            }

            // ✅ LOGIC ĐĂNG NHẬP ĐÚNG:
            // Tìm user trong Application List khớp cả username VÀ password
            User user = UserList.FirstOrDefault(u =>
                u.Username.Equals(tenDangNhap, StringComparison.OrdinalIgnoreCase) &&
                u.Password == matKhau
            );

            // --- 1. Đăng nhập THÀNH CÔNG ---
            if (user != null)
            {
                // ✅ SỬA LỖI QUAN TRỌNG: Lưu toàn bộ đối tượng User vào Session
                Session["CurrentUser"] = user;
                // (Không cần Session["VaiTro"] nữa vì đã có user.Role)

                // Phân quyền
                if (user.Role == "admin")
                {
                    // Admin thì về trang Quản lý hệ thống
                    Response.Redirect("QLHeThong.aspx", false);
                }
                else // (user.Role == "user" hoặc vai trò khác)
                {
                    // User thì kiểm tra ReturnUrl (để quay lại giỏ hàng, v.v.)
                    string returnUrl = hdnReturnUrl?.Value; // Dùng ? để tránh lỗi nếu control null

                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        Response.Redirect(returnUrl, false);
                    }
                    else
                    {
                        Response.Redirect("TrangChu.aspx", false);
                    }
                }
                Context.ApplicationInstance.CompleteRequest();
            }
            // --- 2. Đăng nhập THẤT BẠI ---
            else
            {
                ShowLoginError("❌ Sai tên đăng nhập hoặc mật khẩu!");
            }
        }

        /// <summary>
        /// Hàm trợ giúp hiển thị lỗi đăng nhập (Giữ nguyên từ code của bạn)
        /// </summary>
        private void ShowLoginError(string message)
        {
            txtTenDangNhap.Attributes["placeholder"] = message;
            txtMatKhau.Attributes["placeholder"] = "❌ Thử lại!";
            txtTenDangNhap.Text = "";
            txtMatKhau.Text = "";

            // Đảm bảo các control này tồn tại và được gán ID trong file .aspx
            if (txtTenDangNhap != null) txtTenDangNhap.CssClass += " error shake";
            if (txtMatKhau != null) txtMatKhau.CssClass += " error shake";
        }
    }
}
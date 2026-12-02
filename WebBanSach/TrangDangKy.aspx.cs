using System;
using System.Collections.Generic;
using System.Linq; // Cần cho .Any() và .All(char.IsDigit)
using System.Web;
using System.Web.UI;
using WebBanSach; // Đảm bảo using namespace chứa Class User

namespace WebBanSach
{
    public partial class TrangDangKy : System.Web.UI.Page
    {
        // (Bạn cần đảm bảo đã khai báo các control này trong file .designer.cs nếu cần)
        // protected System.Web.UI.WebControls.TextBox txtPhone;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Không cần gì đặc biệt ở đây
        }

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            var users = Application["UserList"] as List<User>;
            if (users == null)
            {
                users = new List<User>();
            }

            string username = txtTenDangNhap.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtMatKhau.Text.Trim();
            string confirm = txtNhapLai.Text.Trim();
            string phone = txtPhone.Text.Trim(); // ✅ LẤY SỐ ĐIỆN THOẠI

            // Kiểm tra hợp lệ phía server 
            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirm) ||
                string.IsNullOrEmpty(phone)) // ✅ Thêm SĐT vào kiểm tra rỗng
            {
                ShowError("⚠ Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (password != confirm)
            {
                ShowError("❌ Mật khẩu nhập lại không khớp!");
                return;
            }

            // ✅ Kiểm tra SĐT (10 chữ số)
            if (phone.Length != 10 || !phone.All(char.IsDigit))
            {
                ShowError("❌ Số điện thoại phải là 10 chữ số!");
                return;
            }

            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                ShowError("❌ Tên đăng nhập đã tồn tại!");
                return;
            }

            // ✅ SỬA LỖI CS7036: Gọi hàm tạo 4 tham số
            users.Add(new User(username, password, "user", phone));

            Application.Lock();
            Application["UserList"] = users;
            Application.UnLock();

            ShowSuccess("✅ Đăng ký thành công! Đang chuyển đến trang đăng nhập...");
            Response.AddHeader("REFRESH", "1.5;URL=TrangDangNhap.aspx");
        }

        private void ShowError(string message)
        {
            lblMsg.Text = message;
            lblMsg.ForeColor = System.Drawing.Color.Red;
            lblMsg.Visible = true;
        }

        private void ShowSuccess(string message)
        {
            lblMsg.Text = message;
            lblMsg.ForeColor = System.Drawing.Color.Green;
            lblMsg.Visible = true;
        }
    }
}
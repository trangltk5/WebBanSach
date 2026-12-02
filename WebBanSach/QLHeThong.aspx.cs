using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

// ✅ CHẮC CHẮN RẰNG BẠN CÓ USING ĐÚNG NAMESPACE CỦA CLASS "User"
// Nếu class User của bạn nằm ở namespace khác, hãy thay "WebBanSach"
using WebBanSach;

namespace WebBanSach
{
    public partial class QLHeThong : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // ✅ SỬA LẠI: Lấy đúng đối tượng User từ Session
            var currentUser = Session["CurrentUser"] as User;

            // 1️⃣ Trường hợp: Chưa đăng nhập
            if (currentUser == null)
            {
                // (Hãy chắc chắn tên file đăng nhập của bạn là TrangDangNhap.aspx)
                Response.Redirect("TrangDangNhap.aspx");
                return;
            }

            // 2️⃣ Trường hợp: Đã đăng nhập nhưng không phải Admin
            if (currentUser.Role != "admin")
            {
                Response.Redirect("TrangChu.aspx");
                return;
            }

            // 3️⃣ Trường hợp: Là Admin (chạy lần đầu)
            if (!IsPostBack)
            {
                lblWelcomeAdmin.Text = $"Xin chào, Quản trị viên <b>{currentUser.Username}</b>!";
            }
        }
    }
}
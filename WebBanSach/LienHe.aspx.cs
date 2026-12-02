using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebBanSach
{
    public partial class LienHe : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnGui_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu người dùng nhập
            string hoTen = txtHoTen.Text.Trim();
            string email = txtEmail.Text.Trim();
            string noiDung = txtNoiDung.Text.Trim();

            // Bạn có thể xử lý gửi email, lưu DB... ở đây.
            // Ở ví dụ này, mình chỉ hiển thị thông báo.
            lblThongBao.Text = $"Cảm ơn {hoTen}! Chúng tôi đã nhận được phản hồi của bạn.";
        }
    }
}
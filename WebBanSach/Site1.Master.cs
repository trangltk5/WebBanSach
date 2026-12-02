using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls; // Thêm thư viện này
using System.Data; // Thêm thư viện này
using System.Web; // Thêm thư viện này

namespace WebBanSach
{
    public partial class Site1 : MasterPage
    {
      
        protected void Page_Load(object sender, EventArgs e)
        {
            CapNhatTrangThaiDangNhap();
            // Logic ẩn/hiện menu của bạn (Giữ nguyên)
            string currentPage = System.IO.Path.GetFileName(Request.Path);
            if (menu != null) // Kiểm tra xem menu có tồn tại không
            {
                if (currentPage.Equals("TrangChu.aspx", StringComparison.OrdinalIgnoreCase))
                    menu.Visible = false;
                else
                    menu.Visible = true;
            }
            
            if (!IsPostBack)
            {
                // Chỉ gọi Cập nhật đăng nhập ở đây
                
            }
        }

        /**
         * SỬA LỖI THỜI ĐIỂM: Dùng Page_PreRender để cập nhật giỏ hàng
         * Sự kiện này chạy SAU KHI các trang con (TrangChu, GioHang)
         * đã xử lý xong logic (thêm/xóa/sửa giỏ hàng).
         * Đảm bảo chúng ta luôn lấy được số lượng MỚI NHẤT.
         */
        protected void Page_PreRender(object sender, EventArgs e)
        {
           
            CapNhatSoLuongGioHang();
        }


        /**
         * SỬA LỖI TÊN SESSION: Dùng "CurrentUser"
         * Cập nhật hiển thị khi người dùng đăng nhập hoặc đăng xuất
         */
        public void CapNhatTrangThaiDangNhap()
        {
            // Lấy giá trị từ Session["CurrentUser"]
            object sessionValue = Session["CurrentUser"];
            string tenDangNhap = null;
            string vaiTro = null;

            if (sessionValue != null)
            {
                // 🌟 SỬA ĐỔI: Ép kiểu về đối tượng User (chính xác như bạn đã lưu)
                if (sessionValue is WebBanSach.User userObject)
                {
                    tenDangNhap = userObject.Username;
                    vaiTro = userObject.Role;
                }
                // Giữ lại logic cũ (chỉ đọc string và vai trò riêng) để phòng ngừa
                else if (sessionValue is string userNameString)
                {
                    tenDangNhap = userNameString;
                    vaiTro = Session["VaiTro"] as string;
                }
            }

            // Kiểm tra các control có tồn tại (Bổ sung lnkDangKy và lblChao)
            if (lnkDangNhap == null || lnkDangKy == null || pnlDaDangNhap == null || lblChao == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(tenDangNhap))
            {
                // ✅ Đã đăng nhập
                lnkDangNhap.Visible = false;
                lnkDangKy.Visible = false;
                pnlDaDangNhap.Visible = true;
                lblChao.Text = $"Xin chào, {tenDangNhap}!";

                // Logic chuyển hướng admin (Giữ nguyên)
                if (Session["DaChuyenHuongAdmin"] == null && vaiTro == "admin")
                {
                    Session["DaChuyenHuongAdmin"] = true;
                    Response.Redirect("QLHeThong.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
            }
            else
            {
                // Chưa đăng nhập
                lnkDangNhap.Visible = true;
                lnkDangKy.Visible = true;
                pnlDaDangNhap.Visible = false;
            }
        }
        /**
         * Xử lý Đăng xuất
         */
        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear(); // Xóa toàn bộ session
            Session.Abandon();
            Response.Redirect("TrangChu.aspx");
        }

        /**
         * SỬA LỖI LOGIC GIỎ HÀNG: Dùng DataTable
         * Hiển thị số lượng sản phẩm trong giỏ
         */
        public void CapNhatSoLuongGioHang()
        {
            // Lấy giỏ hàng từ Session (kiểu DataTable)
            DataTable dt = Session["GioHang"] as DataTable;
            int tongSoLuong = 0;

            if (dt != null && dt.Rows.Count > 0)
            {
                try
                {
                    // Tính TỔNG SỐ LƯỢNG (Sum cột "SoLuong")
                    tongSoLuong = dt.AsEnumerable().Sum(row => row.Field<int>("SoLuong"));
                }
                catch (Exception)
                {
                    tongSoLuong = 0; // Đặt là 0 nếu giỏ hàng rỗng
                }
            }

            // Cập nhật text cho Label (ID phải khớp với file .aspx)
            if (lblSoLuongGioHang != null)
            {
                lblSoLuongGioHang.Text = tongSoLuong.ToString();
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // 1. Lấy từ khóa từ "txtSearch" (đã đổi tên)
            string tuKhoa = txtSearch.Text.Trim();

            // 2. Kiểm tra xem từ khóa có rỗng không
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                // 3. Mã hóa từ khóa
                string tuKhoaMaHoa = Server.UrlEncode(tuKhoa);

                // 4. Chuyển hướng
                Response.Redirect("~/TrangTimKiem.aspx?search=" + tuKhoaMaHoa);
            }
            else
            {
                // Nếu không nhập gì, vẫn chuyển đến trang tìm kiếm
                Response.Redirect("~/TrangTimKiem.aspx");
            }
        }
    }
}
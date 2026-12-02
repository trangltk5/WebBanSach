using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using System.Web; // Cần cho Session

// Giả sử class User của bạn nằm trong namespace WebBanSach
using WebBanSach;

namespace WebBanSach
{
    // Đổi tên namespace nếu cần thiết
    public partial class TrangQuanLyDonHang : System.Web.UI.Page
    {
        // Property để truy cập danh sách đơn hàng
        private List<Order> OrderList => Application["Orders"] as List<Order>;

        protected void Page_Load(object sender, EventArgs e)
        {
            // ✅ KIỂM TRA PHÂN QUYỀN ADMIN
            var currentUser = Session["CurrentUser"] as User;
            if (currentUser == null || currentUser.Role != "admin")
            {
                Response.Redirect("TrangDangNhap.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            // Nếu Application["Orders"] chưa có, tạo dữ liệu mẫu
            if (Application["Orders"] == null)
            {
                var orders = new List<Order>()
                {
                    new Order { OrderCode = "DH001", Buyer = "Nguyễn Văn A", CreatedDate = new DateTime(2025,10,28), Total = 980000, Status = "Chờ xử lý" },
                    new Order { OrderCode = "DH002", Buyer = "Trần Thị B", CreatedDate = new DateTime(2025,10,29), Total = 475000, Status = "Đang giao" },
                    new Order { OrderCode = "DH003", Buyer = "Phạm Văn C", CreatedDate = new DateTime(2025,10,30), Total = 1250000, Status = "Đã giao" },
                    new Order { OrderCode = "DH004", Buyer = "Lê Thị D", CreatedDate = new DateTime(2025,10,30), Total = 620000, Status = "Đã hủy" }
                };

                Application.Lock();
                Application["Orders"] = orders; // 🔹 Lưu vào Application
                Application.UnLock();
            }

            var orderList = OrderList;
            rptOrders.DataSource = orderList;
            rptOrders.DataBind();

            // Cập nhật thống kê
            lblCount.Text = $"{orderList.Count} đơn hàng";
            decimal totalRevenue = orderList.Where(o => o.Status == "Đã giao").Sum(o => o.Total);
            lblTotalAmount.Text = $"{totalRevenue:N0}đ";
        }

        /// <summary>
        /// Hàm trả về Class CSS dựa trên Trạng thái
        /// </summary>
        public string GetStatusClass(string status)
        {
            switch (status)
            {
                case "Chờ xử lý": return "pending";
                case "Đang giao": return "shipping";
                case "Đã giao": return "done";
                case "Đã hủy": return "cancel";
                default: return "";
            }
        }

        /// <summary>
        /// Xử lý các lệnh ViewDetail và DeleteOrder từ Repeater
        /// </summary>
        protected void rptOrders_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string orderCode = e.CommandArgument.ToString();

            if (e.CommandName == "ViewDetail")
            {
                // Chuyển hướng sang trang chi tiết đơn hàng (cần tạo TrangChiTietDonHang.aspx)
                Response.Redirect($"TrangChiTietDonHang.aspx?code={orderCode}");
            }
            else if (e.CommandName == "DeleteOrder")
            {
                // Xử lý logic xóa đơn hàng
                Application.Lock();
                var orderToRemove = OrderList.FirstOrDefault(o => o.OrderCode == orderCode);

                if (orderToRemove != null)
                {
                    OrderList.Remove(orderToRemove);
                    // Không cần gán lại OrderList vì nó là reference type
                }
                Application.UnLock();

                // Tải lại danh sách
                LoadOrders();
            }
        }

        /// <summary>
        /// Class định nghĩa đối tượng Đơn hàng
        /// </summary>
        public class Order
        {
            public string OrderCode { get; set; }
            public string Buyer { get; set; }
            public DateTime CreatedDate { get; set; }
            public decimal Total { get; set; }
            public string Status { get; set; }
        }
    }
}
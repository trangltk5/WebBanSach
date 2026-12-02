using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WebBanSach; // Import namespace chứa class SanPham và User

namespace WebBanSach
{
    public partial class TrangThemSanPham : System.Web.UI.Page
    {
        // Khai báo controls
        protected System.Web.UI.WebControls.TextBox txtTenSP;
        protected System.Web.UI.WebControls.TextBox txtTacGia;
        protected System.Web.UI.WebControls.TextBox txtNXB;
        protected System.Web.UI.WebControls.TextBox txtGia;
        protected System.Web.UI.WebControls.DropDownList ddlDanhMuc;
        protected System.Web.UI.WebControls.FileUpload fuAnh;
        protected System.Web.UI.WebControls.TextBox txtMoTa;
        protected System.Web.UI.WebControls.Label lblMessage;

        // Property truy cập danh sách sản phẩm
        private List<SanPham> SanPhamList => Application["SanPhamList"] as List<SanPham>;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Khởi tạo danh sách sản phẩm nếu chưa có
            if (Application["SanPhamList"] == null)
            {
                Application["SanPhamList"] = new List<SanPham>();
            }

            if (!IsPostBack)
            {
                // Gán giá trị mặc định cho trường ẩn Ngày thêm
                var txtNgayThem = FindControl("txtNgayThem") as System.Web.UI.WebControls.TextBox;
                if (txtNgayThem != null)
                {
                    txtNgayThem.Text = DateTime.Now.ToString("yyyy-MM-dd");
                }
            }
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = isError ? ("❌ Lỗi: " + message) : ("✅ " + message);
            lblMessage.ForeColor = isError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            lblMessage.Visible = true;
        }

        private int GetNextMaSP()
        {
            if (SanPhamList == null || !SanPhamList.Any())
            {
                return 1;
            }
            return SanPhamList.Max(p => p.MaSP) + 1;
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ form (cả hiện và ẩn)
            string ten = txtTenSP.Text.Trim();
            string tacgia = txtTacGia.Text.Trim();
            string nxb = txtNXB.Text.Trim();
            string danhmuc = ddlDanhMuc.SelectedValue;
            string motaChiTiet = txtMoTa.Text.Trim();

            // Lấy dữ liệu từ các trường ẩn (sử dụng FindControl)
            string ngayThem = (FindControl("txtNgayThem") as System.Web.UI.WebControls.TextBox)?.Text ?? DateTime.Now.ToString("yyyy-MM-dd");
            string trangThai = (FindControl("ddlTrangThai") as System.Web.UI.WebControls.DropDownList)?.SelectedValue ?? "Đang bán";
            string motaNgan = (FindControl("txtMoTaNgan") as System.Web.UI.WebControls.TextBox)?.Text ?? "Mô tả ngắn mặc định.";
            int soLuong = 0;

            string hinhAnhPath = "";
            double giaCu = 0; // ✅ MẶC ĐỊNH GIÁ CŨ LÀ 0
            double giaMoi = 0;

            // 1. Validation Bắt buộc
            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(tacgia) || string.IsNullOrEmpty(danhmuc) || danhmuc == "")
            {
                ShowMessage("Vui lòng nhập đầy đủ Tên sản phẩm, Tác giả và chọn Danh mục.", true);
                return;
            }

            // 2. Validation Giá bán
            if (!double.TryParse(txtGia.Text.Trim(), out giaMoi) || giaMoi <= 0)
            {
                ShowMessage("Giá bán không hợp lệ. Vui lòng nhập số lớn hơn 0.", true);
                return;
            }

            // 3. Validation Số lượng
            var txtSoLuong = FindControl("txtSoLuong") as System.Web.UI.WebControls.TextBox;
            if (!int.TryParse(txtSoLuong?.Text.Trim() ?? "0", out soLuong) || soLuong < 0)
            {
                // Nếu người dùng không nhập hoặc nhập sai, gán mặc định
                soLuong = 50;
            }


            // 4. Validation File Ảnh
            if (!fuAnh.HasFile)
            {
                ShowMessage("Vui lòng chọn ảnh cho sản phẩm.", true);
                return;
            }

            // 5. Xử lý Lưu ảnh
            try
            {
                string folder = Server.MapPath("~/Image/");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string fileName = Path.GetFileNameWithoutExtension(fuAnh.FileName)
                                 + "_" + DateTime.Now.ToString("yyyyMMddHHmmss")
                                 + Path.GetExtension(fuAnh.FileName);

                hinhAnhPath = "Image/" + fileName;
                fuAnh.SaveAs(Path.Combine(folder, fileName));
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi lưu file ảnh: " + ex.Message, true);
                return;
            }

            // 6. Tạo MaSP và thêm vào danh sách
            Application.Lock();

            int newMaSP = GetNextMaSP();

            SanPham newProduct = new SanPham(
                newMaSP,
                ten,
                giaCu, // ✅ Luôn là 0
                giaMoi, // ✅ Là giá từ txtGia
                motaNgan,
                hinhAnhPath,
                new List<string>(),
                motaChiTiet,
                tacgia,
                nxb,
                danhmuc,
                soLuong,
                ngayThem,
                trangThai
            );

            SanPhamList.Add(newProduct);
            Application.UnLock();

            // 7. Thông báo thành công và chuyển hướng
            ShowMessage($"Đã thêm sản phẩm '{ten}' thành công! Mã SP: {newMaSP}", false);

            Response.Redirect("TrangDanhSachSP.aspx");
        }

        protected void btnHuy_Click(object sender, EventArgs e)
        {
            Response.Redirect("TrangDanhSachSP.aspx");
        }
    }
}
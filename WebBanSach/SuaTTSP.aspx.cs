using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace WebBanSach
{
    public partial class SuaTTSP : System.Web.UI.Page
    {
        // Lấy nguồn dữ liệu
        private List<SanPham> SanPhamList => Application["SanPhamList"] as List<SanPham>;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 1. Lấy MaSP từ QueryString
                string maStr = Request.QueryString["id"];
                if (string.IsNullOrEmpty(maStr) || !int.TryParse(maStr, out int maSP))
                {
                    lblThongBao.Text = "Không tìm thấy mã sản phẩm cần sửa.";
                    lblThongBao.Visible = true;
                    return;
                }

                if (SanPhamList == null)
                {
                    lblThongBao.Text = "Lỗi dữ liệu: Danh sách sản phẩm chưa được khởi tạo.";
                    lblThongBao.Visible = true;
                    return;
                }

                // 2. Tìm sản phẩm
                var sp = SanPhamList.FirstOrDefault(s => s.MaSP == maSP);
                if (sp == null)
                {
                    lblThongBao.Text = $"Không tìm thấy sản phẩm có mã: {maSP}";
                    lblThongBao.Visible = true;
                    return;
                }

                // 3. Hiển thị dữ liệu lên form
                txtMaSP.Text = sp.MaSP.ToString();
                txtTenSP.Text = sp.TenSP;
                txtGiaCu.Text = sp.GiaCu.ToString();
                txtGiaMoi.Text = sp.GiaMoi.ToString();
                txtTacGia.Text = sp.TacGia;
                txtNXB.Text = sp.NXB;

                // Thuộc tính quản lý
                txtDanhMuc.Text = sp.DanhMuc;
                txtSoLuong.Text = sp.SoLuong.ToString();
                // Định dạng lại ngày nếu cần (giả sử bạn muốn chỉnh sửa dễ dàng)
                txtNgayThem.Text = sp.NgayThem;
                ddlTrangThai.SelectedValue = sp.TrangThai ?? "Đang bán";

                // Ẩn/Hiển thị các trường ít dùng
                txtMoTaNgan.Text = sp.MoTaNgan;
                txtMoTaChiTiet.Text = sp.MoTaChiTiet;
                txtAnhPhu.Text = string.Join(";", sp.AnhPhu); // Lưu List<string> thành chuỗi để giữ nguyên

                // Ảnh
                imgPreview.ImageUrl = string.IsNullOrEmpty(sp.HinhAnh) ? "images/no-cover.png" : sp.HinhAnh;
            }
        }

        protected void btnLuu_Click(object sender, EventArgs e)
        {
            var ds = SanPhamList;
            if (ds == null || !int.TryParse(txtMaSP.Text, out int maSP)) return;

            var sp = ds.FirstOrDefault(s => s.MaSP == maSP);
            if (sp != null)
            {
                // 1. Cập nhật dữ liệu từ form
                sp.TenSP = txtTenSP.Text.Trim();
                sp.TacGia = txtTacGia.Text.Trim();
                sp.NXB = txtNXB.Text.Trim();
                sp.DanhMuc = txtDanhMuc.Text.Trim();
                sp.NgayThem = txtNgayThem.Text.Trim();
                sp.TrangThai = ddlTrangThai.SelectedValue;

                sp.MoTaNgan = txtMoTaNgan.Text;
                sp.MoTaChiTiet = txtMoTaChiTiet.Text;

                // Cập nhật giá và số lượng (đảm bảo parse thành công)
                if (double.TryParse(txtGiaCu.Text, out double giaCu)) sp.GiaCu = giaCu;
                if (double.TryParse(txtGiaMoi.Text, out double giaMoi)) sp.GiaMoi = giaMoi;
                if (int.TryParse(txtSoLuong.Text, out int soLuong)) sp.SoLuong = soLuong;

                // 2. Xử lý Upload Ảnh
                if (fuAnh.HasFile)
                {
                    string folderPath = Server.MapPath("~/Image/");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string fileName = Path.GetFileName(fuAnh.FileName);
                    string savePath = Path.Combine(folderPath, fileName);
                    fuAnh.SaveAs(savePath);

                    // Cập nhật đường dẫn ảnh (đường dẫn tương đối)
                    sp.HinhAnh = "Image/" + fileName;
                }

                // 3. Cập nhật Application và Chuyển hướng
                Application.Lock();
                // Không cần gán lại ds = Application["SanPhamList"] vì ds là tham chiếu đến List trong Application
                Application.UnLock();

                Response.Redirect("TrangDanhSachSP.aspx");
            }
            else
            {
                lblThongBao.Text = "Lỗi: Không tìm thấy sản phẩm để lưu.";
                lblThongBao.Visible = true;
            }
        }
    }
}
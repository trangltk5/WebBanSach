using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data; // <-- Cần thư viện này cho Giỏ Hàng

namespace WebBanSach
{
    public partial class TrangChiTiet : System.Web.UI.Page
    {
        // Controls (Đã có)
        protected System.Web.UI.HtmlControls.HtmlInputText txtSoLuong;
        protected Repeater rptSanPhamCungDanhMuc;

        // ===== SỬA DÒNG 1: KHAI BÁO REPEATER SÁCH BÁN CHẠY =====
        protected Repeater rptSachBanChay; // <-- Khai báo control này

        // Biến toàn cục để lưu danh sách và ID
        private List<SanPham> fullProductList;
        private int currentProductID;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Lấy danh sách sản phẩm (TỐT HƠN NÊN LẤY 1 LẦN Ở ĐẦU)
            if (Application["SanPhamList"] != null)
            {
                fullProductList = (List<SanPham>)Application["SanPhamList"];
            }
            else
            {
                Response.Redirect("TrangChu.aspx"); // Không thể chạy nếu không có dữ liệu
                return;
            }

            if (!IsPostBack)
            {
                // Lấy ID từ URL
                if (!int.TryParse(Request.QueryString["id"], out currentProductID))
                {
                    Response.Redirect("TrangChu.aspx"); // ID không hợp lệ
                    return;
                }

                // Lưu ID vào ViewState để dùng khi PostBack (nhấn nút)
                ViewState["CurrentProductID"] = currentProductID;

                HienThiChiTietSanPham();
                HienThiSanPhamCungDanhMuc();
                HienThiSachBanChay(); // (Giữ nguyên)
            }
        }

        private void HienThiChiTietSanPham()
        {
            // Không cần lấy lại 'fullProductList' (đã có ở Page_Load)
            // Không cần lấy lại 'maSP' (đã có 'currentProductID')

            SanPham sp = fullProductList.FirstOrDefault(p => p.MaSP == currentProductID);

            if (sp != null)
            {
                // (Toàn bộ logic gán dữ liệu của bạn đã đúng, giữ nguyên)
                Page.Title = sp.TenSP;
                lblBreadcrumbTenSach.Text = sp.TenSP;
                lblTenSach.Text = sp.TenSP;
                lblTacGia.Text = sp.TacGia;
                lblNXB.Text = sp.NXB;
                lblMoTaNgan.Text = sp.MoTaNgan;
                imgAnhChinh.ImageUrl = sp.HinhAnh;
                imgAnhChinh.AlternateText = sp.TenSP;

                StringBuilder sbAnhPhu = new StringBuilder();
                sbAnhPhu.Append($"<img src=\"{sp.HinhAnh}\" alt=\"Ảnh chính\" onclick=\"setMainImage(this.src)\" />");
                foreach (var anh in sp.AnhPhu)
                {
                    sbAnhPhu.Append($"<img src=\"{anh}\" alt=\"Ảnh phụ\" onclick=\"setMainImage(this.src)\" />");
                }
                ltAnhPhu.Text = sbAnhPhu.ToString();

                lblGiaMoi.Text = sp.GiaMoiHienThi;
                if (sp.GiaCu > 0)
                {
                    lblGiaCu.Text = sp.GiaCuHienThi;
                    lblGiaCu.Visible = true;
                }
                else
                {
                    lblGiaCu.Text = "";
                    lblGiaCu.Visible = false;
                }
                ltGioiThieu.Text = sp.MoTaChiTiet;
            }
            else
            {
                // Xử lý nếu không tìm thấy ID
                Response.Redirect("TrangChu.aspx");
            }
        }

        private void HienThiSanPhamCungDanhMuc()
        {
            // (SỬA LOGIC) Lọc đúng theo danh mục, trừ sản phẩm hiện tại
            SanPham spHienTai = fullProductList.FirstOrDefault(p => p.MaSP == currentProductID);
            if (spHienTai == null) return;

            var sanPhamCungDanhMuc = fullProductList
                .Where(p => p.DanhMuc == spHienTai.DanhMuc && p.MaSP != currentProductID)
                .Take(8) // Lấy 8 sản phẩm gợi ý
                .ToList();

            rptSanPhamCungDanhMuc.DataSource = sanPhamCungDanhMuc;
            rptSanPhamCungDanhMuc.DataBind();
        }

        // (Hàm này của bạn đã OK, giữ nguyên)
        private void HienThiSachBanChay()
        {
            if (fullProductList == null) return;
            var idsBanChay = new List<int> { 8, 7, 19, 22 };
            var sachBanChay = idsBanChay
                .Select(id => fullProductList.FirstOrDefault(p => p.MaSP == id))
                .Where(p => p != null)
                .ToList();
            rptSachBanChay.DataSource = sachBanChay;
            rptSachBanChay.DataBind();
        }

        // ===== CÁC HÀM SỰ KIỆN CLICK BỊ THIẾU =====

        /// <summary>
        /// Nút "Thêm vào giỏ"
        /// </summary>
        protected void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            if (ViewState["CurrentProductID"] != null)
            {
                int maSP = (int)ViewState["CurrentProductID"];
                int soLuong = int.Parse(txtSoLuong.Value); // Lấy số lượng từ input

                ThemSanPhamVaoGio(maSP, soLuong);

                // Hiển thị thông báo (Cần có Label 'lblThongBao' trong .aspx)
                lblThongBao.Text = "Đã thêm sản phẩm vào giỏ hàng!";
                lblThongBao.Visible = true;
            }
        }

        /// <summary>
        /// Nút "Mua ngay"
        /// </summary>
        protected void btnMuaNgay_Click(object sender, EventArgs e)
        {
            if (ViewState["CurrentProductID"] != null)
            {
                int maSP = (int)ViewState["CurrentProductID"];
                int soLuong = int.Parse(txtSoLuong.Value); // Lấy số lượng từ input

                // 1. Thêm vào giỏ
                ThemSanPhamVaoGio(maSP, soLuong);

                // 2. Chuyển ngay đến trang thanh toán
                Response.Redirect("ThanhToan.aspx");
            }
        }

        /// <summary>
        /// Xử lý nút "Thêm vào giỏ" cho Repeater Gợi Ý
        /// </summary>
        protected void rptGoiY_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                int maSP = Convert.ToInt32(e.CommandArgument);
                ThemSanPhamVaoGio(maSP, 1); // Thêm 1 sản phẩm

                // Hiển thị thông báo
                lblThongBao.Text = "Đã thêm sản phẩm gợi ý vào giỏ hàng!";
                lblThongBao.Visible = true;
            }
        }

        /// <summary>
        /// Hàm chung để thêm SP vào giỏ (Logic DataTable giống TrangTimKiem)
        /// </summary>
        private void ThemSanPhamVaoGio(int maSP, int soLuong)
        {
            DataTable gioHang = Session["GioHang"] as DataTable;

            if (gioHang == null)
            {
                gioHang = new DataTable();
                gioHang.Columns.Add("MaSP", typeof(int));
                gioHang.Columns.Add("TenSP", typeof(string));
                gioHang.Columns.Add("HinhAnh", typeof(string));
                gioHang.Columns.Add("Gia", typeof(double));
                gioHang.Columns.Add("SoLuong", typeof(int));
                gioHang.Columns.Add("ThanhTien", typeof(double));
            }

            if (gioHang.PrimaryKey.Length == 0)
            {
                gioHang.PrimaryKey = new DataColumn[] { gioHang.Columns["MaSP"] };
            }

            DataRow existingRow = gioHang.Rows.Find(maSP);
            SanPham sp = fullProductList.FirstOrDefault(p => p.MaSP == maSP);
            if (sp == null) return; // Không tìm thấy SP

            if (existingRow != null)
            {
                // Nếu đã có: Cộng dồn số lượng
                int soLuongMoi = (int)existingRow["SoLuong"] + soLuong;
                double gia = Convert.ToDouble(existingRow["Gia"]);

                existingRow["SoLuong"] = soLuongMoi;
                existingRow["ThanhTien"] = gia * soLuongMoi;
            }
            else
            {
                // Nếu chưa có: Thêm dòng mới
                DataRow newRow = gioHang.NewRow();
                newRow["MaSP"] = sp.MaSP;
                newRow["TenSP"] = sp.TenSP;
                newRow["HinhAnh"] = sp.HinhAnh;
                newRow["Gia"] = sp.GiaMoi;
                newRow["SoLuong"] = soLuong; // Lấy số lượng từ input
                newRow["ThanhTien"] = sp.GiaMoi * soLuong;
                gioHang.Rows.Add(newRow);
            }

            Session["GioHang"] = gioHang;

            // Cập nhật số lượng trên MasterPage
            if (this.Master is Site1)
            {
                ((Site1)this.Master).CapNhatSoLuongGioHang();
            }
        }
    }
}
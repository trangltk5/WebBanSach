using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data; // Cần thiết cho PagedDataSource và Giỏ hàng

namespace WebBanSach // Đảm bảo namespace này khớp với tệp .aspx của bạn
{
    public partial class TrangTimKiem : System.Web.UI.Page
    {
        // Danh sách sản phẩm đầy đủ từ Application
        private List<SanPham> fullProductList;

        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Lấy danh sách sản phẩm gốc từ Application
            if (Application["SanPhamList"] != null)
            {
                fullProductList = (List<SanPham>)Application["SanPhamList"];
            }
            else
            {
                fullProductList = new List<SanPham>(); // Khởi tạo rỗng
            }

            if (!IsPostBack)
            {
                // 2. Lấy từ khóa tìm kiếm (nếu có) từ trang trước
                string searchTerm = Request.QueryString["search"];

                // 3. Tải các bộ lọc động (NHÀ XUẤT BẢN)
                LoadDynamicFilters();

                // 4. Lọc ban đầu dựa trên từ khóa
                List<SanPham> initialResults = FilterProducts(searchTerm);

                // 5. Lưu kết quả đã lọc vào ViewState để phân trang
                ViewState["FilteredResults"] = initialResults;
                CurrentPage = 0; // Đặt lại về trang đầu tiên

                // 6. Hiển thị dữ liệu
                BindDataToRepeater();
            }
        }

        /// <summary>
        /// Tải bộ lọc NHÀ XUẤT BẢN động
        /// </summary>
        private void LoadDynamicFilters()
        {
            if (fullProductList != null && fullProductList.Any())
            {
                // ---- Tải Nhà Xuất Bản (chkNPH) ----
                var danhSachNXB = fullProductList
                                    .Select(p => p.NXB)
                                    .Distinct()
                                    .OrderBy(nxb => nxb);

                chkNPH.Items.Clear();
                foreach (string nxb in danhSachNXB)
                {
                    if (!string.IsNullOrEmpty(nxb))
                    {
                        chkNPH.Items.Add(new ListItem(nxb));
                    }
                }
            }
        }


        #region == Lọc và Tìm kiếm ==

        /// <summary>
        /// Sự kiện khi nhấn nút "Áp dụng lọc"
        /// </summary>
        protected void btnLoc_Click(object sender, EventArgs e)
        {
            string searchTerm = Request.QueryString["search"];
            List<SanPham> filteredResults = FilterProducts(searchTerm);
            ViewState["FilteredResults"] = filteredResults;
            CurrentPage = 0;
            BindDataToRepeater();
        }

        /// <summary>
        /// Hàm logic chính để lọc sản phẩm
        /// </summary>
        private List<SanPham> FilterProducts(string searchTerm)
        {
            // Bắt đầu với danh sách đầy đủ
            IEnumerable<SanPham> results = fullProductList.AsEnumerable();

            // --- 1. LỌC THEO TỪ KHÓA TÌM KIẾM (Tên Sách & Danh Mục) ---
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower().Trim();
                results = results.Where(p =>
                    p.TenSP.ToLower().Contains(searchTerm) ||
                    p.DanhMuc.ToLower().Contains(searchTerm) // Tìm theo Danh Mục
                );
            }

            // --- 2. Lọc theo GIÁ (chkGia) ---
            List<string> selectedPrices = GetSelectedCheckboxValues(chkGia, false);
            if (selectedPrices.Any())
            {
                results = results.Where(p => {
                    bool matchesAnyRange = false;
                    foreach (string range in selectedPrices)
                    {
                        if (IsPriceInRange(p.GiaMoi, range))
                        {
                            matchesAnyRange = true;
                            break;
                        }
                    }
                    return matchesAnyRange;
                });
            }

            // --- 3. Lọc theo NHÀ XUẤT BẢN (chkNPH) ---
            List<string> selectedPublishers = GetSelectedCheckboxValues(chkNPH, false);
            if (selectedPublishers.Any())
            {
                // Lọc theo NXB
                results = results.Where(p => selectedPublishers.Contains(p.NXB));
            }

            return results.ToList();
        }

        /// <summary>
        /// Hàm hỗ trợ lấy các giá trị đã chọn từ CheckBoxList
        /// </summary>
        private List<string> GetSelectedCheckboxValues(CheckBoxList cbl, bool parseText)
        {
            List<string> selectedValues = new List<string>();
            foreach (ListItem item in cbl.Items)
            {
                if (item.Selected)
                {
                    if (parseText)
                    {
                        selectedValues.Add(item.Text.Split('(')[0].Trim());
                    }
                    else if (!string.IsNullOrEmpty(item.Value))
                    {
                        selectedValues.Add(item.Value);
                    }
                    else
                    {
                        selectedValues.Add(item.Text);
                    }
                }
            }
            return selectedValues;
        }

        /// <summary>
        /// Hàm hỗ trợ kiểm tra giá có nằm trong khoảng không
        /// </summary>
        private bool IsPriceInRange(double price, string rangeValue)
        {
            string[] parts = rangeValue.Split('-');
            bool matches = false;
            try
            {
                long min = long.Parse(parts[0]);
                if (parts.Length == 1 || string.IsNullOrEmpty(parts[1]))
                {
                    matches = (price >= min);
                }
                else
                {
                    long max = long.Parse(parts[1]);
                    matches = (price >= min && price <= max);
                }
            }
            catch { /* Bỏ qua lỗi định dạng */ }
            return matches;
        }

        #endregion

        #region == Phân trang và Hiển thị (Giữ nguyên) ==

        public int CurrentPage
        {
            get { return ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 0; }
            set { ViewState["CurrentPage"] = value; }
        }

        private void BindDataToRepeater()
        {
            List<SanPham> results = (List<SanPham>)ViewState["FilteredResults"];
            if (results == null) return;

            lblSoKetQua.Text = results.Count.ToString();

            PagedDataSource pds = new PagedDataSource();

            pds.DataSource = results
                .Select(p => new {
                    MaSach = p.MaSP,
                    TenSach = p.TenSP,
                    AnhBia = p.HinhAnh,
                    GiaBan = p.GiaMoi
                }).ToList();

            pds.AllowPaging = true;
            pds.PageSize = 12; // Số sản phẩm mỗi trang
            pds.CurrentPageIndex = CurrentPage;

            lblPage.Text = (CurrentPage + 1).ToString();
            btnPrev.Enabled = !pds.IsFirstPage;
            btnNext.Enabled = !pds.IsLastPage;

            rptSach.DataSource = pds;
            rptSach.DataBind();
        }

        protected void btnPrev_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 0)
            {
                CurrentPage--;
                BindDataToRepeater();
            }
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            CurrentPage++;
            BindDataToRepeater();
        }

        #endregion

        /// <summary>
        /// (ĐÃ SỬA) Xử lý Thêm vào giỏ hàng (Sửa lỗi PrimaryKey)
        /// </summary>
        protected void rptSach_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                // 1. Lấy MaSP từ CommandArgument
                int maSP = Convert.ToInt32(e.CommandArgument);

                // 2. Lấy giỏ hàng (DataTable) từ Session
                DataTable gioHang = Session["GioHang"] as DataTable;

                // 3. Nếu giỏ hàng chưa tồn tại, tạo mới
                if (gioHang == null)
                {
                    gioHang = new DataTable();
                    // Định nghĩa các cột cho giỏ hàng
                    gioHang.Columns.Add("MaSP", typeof(int));
                    gioHang.Columns.Add("TenSP", typeof(string));
                    gioHang.Columns.Add("HinhAnh", typeof(string));
                    gioHang.Columns.Add("Gia", typeof(double));
                    gioHang.Columns.Add("SoLuong", typeof(int));
                    gioHang.Columns.Add("ThanhTien", typeof(double));
                    // CHƯA ĐẶT KHÓA CHÍNH Ở ĐÂY VỘI
                }

                // 4. (SỬA LỖI) ĐẢM BẢO KHÓA CHÍNH LUÔN TỒN TẠI
                // Đặt khóa chính *sau khi* lấy ra từ Session (hoặc sau khi tạo mới)
                // để đảm bảo dt luôn có khóa chính trước khi Find()
                if (gioHang.PrimaryKey.Length == 0)
                {
                    gioHang.PrimaryKey = new DataColumn[] { gioHang.Columns["MaSP"] };
                }

                // 5. Kiểm tra xem sản phẩm đã có trong giỏ chưa (Bây giờ sẽ không lỗi)
                DataRow existingRow = gioHang.Rows.Find(maSP);

                if (existingRow != null)
                {
                    // Nếu đã có: Tăng số lượng và TÍNH LẠI THÀNH TIỀN
                    int soLuongMoi = (int)existingRow["SoLuong"] + 1;
                    double gia = Convert.ToDouble(existingRow["Gia"]);

                    existingRow["SoLuong"] = soLuongMoi;
                    existingRow["ThanhTien"] = gia * soLuongMoi; // <-- CẬP NHẬT THÀNH TIỀN
                }
                else
                {
                    // Nếu chưa có: Thêm dòng mới
                    // Lấy thông tin sản phẩm đầy đủ từ Application List
                    SanPham sp = fullProductList.FirstOrDefault(p => p.MaSP == maSP);

                    if (sp != null)
                    {
                        DataRow newRow = gioHang.NewRow();
                        newRow["MaSP"] = sp.MaSP;
                        newRow["TenSP"] = sp.TenSP;
                        newRow["HinhAnh"] = sp.HinhAnh;
                        newRow["Gia"] = sp.GiaMoi;
                        newRow["SoLuong"] = 1;
                        newRow["ThanhTien"] = sp.GiaMoi; // <-- THÊM THÀNH TIỀN (Giá * 1)
                        gioHang.Rows.Add(newRow);
                    }
                }

                // 6. Lưu giỏ hàng (DataTable) trở lại Session
                Session["GioHang"] = gioHang;

                // 7. Cập nhật số lượng trên MasterPage
                if (this.Master is Site1)
                {
                    // Gọi hàm CapNhatSoLuongGioHang trên Site1.Master
                    ((Site1)this.Master).CapNhatSoLuongGioHang();
                }
            }
        }
    }
}
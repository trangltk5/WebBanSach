using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data; // Cần thiết cho PagedDataSource và Giỏ hàng

namespace WebBanSach // Đảm bảo namespace chính xác
{
    public partial class DanhSach : System.Web.UI.Page
    {
        // Danh sách sản phẩm đầy đủ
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
                // 2. Lấy tên danh mục từ QueryString
                string danhMuc = Request.QueryString["danhmuc"];

                List<SanPham> baseList; // Danh sách sản phẩm cơ bản của trang này

                if (!string.IsNullOrEmpty(danhMuc))
                {
                    lblTenDanhMuc.Text = danhMuc;

                    // 3. Lọc danh sách sản phẩm chỉ theo danh mục này
                    baseList = fullProductList
                        .Where(p => p.DanhMuc.Equals(danhMuc, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    // Nếu không có danh mục, hiển thị tất cả
                    lblTenDanhMuc.Text = "Tất cả sản phẩm";
                    baseList = fullProductList;
                }

                // 4. Lưu danh sách cơ bản này vào ViewState
                ViewState["BaseList"] = baseList;
                // Danh sách đang hiển thị ban đầu chính là danh sách cơ bản
                ViewState["FilteredList"] = baseList;

                // 5. Tải bộ lọc (NXB) DỰA TRÊN danh sách cơ bản này
                LoadDynamicFilters(baseList);

                // 6. Hiển thị dữ liệu
                CurrentPage = 0;
                BindDataToRepeater();
            }
        }

        /// <summary>
        /// Tải bộ lọc NXB động (chỉ NXB có trong danh mục này)
        /// </summary>
        private void LoadDynamicFilters(List<SanPham> baseList)
        {
            if (baseList != null && baseList.Any())
            {
                var danhSachNXB = baseList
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
            // Lấy danh sách GỐC của danh mục này
            List<SanPham> baseList = (List<SanPham>)ViewState["BaseList"];

            // Lọc lại danh sách GỐC dựa trên checkbox
            List<SanPham> filteredResults = FilterProducts(baseList);

            // Lưu kết quả đã lọc để phân trang
            ViewState["FilteredList"] = filteredResults;
            CurrentPage = 0;
            BindDataToRepeater();
        }

        /// <summary>
        /// Hàm logic chính để lọc (chỉ lọc theo checkbox)
        /// </summary>
        private List<SanPham> FilterProducts(List<SanPham> baseList)
        {
            // Bắt đầu với danh sách GỐC của danh mục
            IEnumerable<SanPham> results = baseList.AsEnumerable();

            // --- 1. Lọc theo GIÁ (chkGia) ---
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

            // --- 2. Lọc theo NHÀ XUẤT BẢN (chkNPH) ---
            List<string> selectedPublishers = GetSelectedCheckboxValues(chkNPH, false);
            if (selectedPublishers.Any())
            {
                results = results.Where(p => selectedPublishers.Contains(p.NXB));
            }

            return results.ToList();
        }

        // (Hàm GetSelectedCheckboxValues và IsPriceInRange giữ nguyên)
        #region "Hàm hỗ trợ"
        private List<string> GetSelectedCheckboxValues(CheckBoxList cbl, bool parseText)
        {
            List<string> selectedValues = new List<string>();
            foreach (ListItem item in cbl.Items)
            {
                if (item.Selected)
                {
                    if (parseText) { selectedValues.Add(item.Text.Split('(')[0].Trim()); }
                    else if (!string.IsNullOrEmpty(item.Value)) { selectedValues.Add(item.Value); }
                    else { selectedValues.Add(item.Text); }
                }
            }
            return selectedValues;
        }

        private bool IsPriceInRange(double price, string rangeValue)
        {
            string[] parts = rangeValue.Split('-');
            bool matches = false;
            try
            {
                long min = long.Parse(parts[0]);
                if (parts.Length == 1 || string.IsNullOrEmpty(parts[1])) { matches = (price >= min); }
                else { long max = long.Parse(parts[1]); matches = (price >= min && price <= max); }
            }
            catch { }
            return matches;
        }
        #endregion

        #endregion

        #region == Phân trang và Hiển thị (Giữ nguyên) ==

        public int CurrentPage
        {
            get { return ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 0; }
            set { ViewState["CurrentPage"] = value; }
        }

        private void BindDataToRepeater()
        {
            // Lấy danh sách (đã lọc) hiện tại từ ViewState
            List<SanPham> results = (List<SanPham>)ViewState["FilteredList"];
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
        /// (GIỮ NGUYÊN) Xử lý Thêm vào giỏ hàng (Dùng DataTable)
        /// </summary>
        protected void rptSach_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                int maSP = Convert.ToInt32(e.CommandArgument);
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

                if (existingRow != null)
                {
                    int soLuongMoi = (int)existingRow["SoLuong"] + 1;
                    double gia = Convert.ToDouble(existingRow["Gia"]);
                    existingRow["SoLuong"] = soLuongMoi;
                    existingRow["ThanhTien"] = gia * soLuongMoi;
                }
                else
                {
                    SanPham sp = fullProductList.FirstOrDefault(p => p.MaSP == maSP);

                    if (sp != null)
                    {
                        DataRow newRow = gioHang.NewRow();
                        newRow["MaSP"] = sp.MaSP;
                        newRow["TenSP"] = sp.TenSP;
                        newRow["HinhAnh"] = sp.HinhAnh;
                        newRow["Gia"] = sp.GiaMoi;
                        newRow["SoLuong"] = 1;
                        newRow["ThanhTien"] = sp.GiaMoi;
                        gioHang.Rows.Add(newRow);
                    }
                }

                Session["GioHang"] = gioHang;

                if (this.Master is Site1)
                {
                    ((Site1)this.Master).CapNhatSoLuongGioHang();
                }
            }
        }
    }
}
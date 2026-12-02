using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using System.Data;

namespace WebBanSach
{
    public partial class TrangDanhSachSP : System.Web.UI.Page
    {
        // Khai báo các control (để tránh lỗi)
        protected Label lblProductCount;
        protected GridView gvProducts;
        protected TextBox txtSearch;
        protected Button btnAdd;

        // Lấy nguồn dữ liệu (Giả định Global.asax đã tạo Application["SanPhamList"] là List<SanPham>)
        private List<SanPham> SanPhamList => Application["SanPhamList"] as List<SanPham>;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (SanPhamList == null && lblProductCount != null)
                {
                    lblProductCount.Text = "Lỗi: Không tìm thấy SanPhamList trong Application.";
                    return;
                }
                LoadData();
            }
        }

        private void LoadData()
        {
            List<SanPham> ds = SanPhamList;
            gvProducts.DataSource = ds;
            gvProducts.DataBind();

            if (lblProductCount != null)
            {
                lblProductCount.Text = $"Hiện có <b>{ds.Count}</b> sản phẩm trong hệ thống.";
            }
        }

        protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int maSP)) return;

            List<SanPham> ds = SanPhamList;
            if (ds == null) return;

            switch (e.CommandName)
            {
                case "EditProduct":
                    Response.Redirect("SuaTTSP.aspx?id=" + maSP);
                    break;

                case "DeleteProduct":
                    Application.Lock();

                    var itemToRemove = ds.FirstOrDefault(sp => sp.MaSP == maSP);
                    if (itemToRemove != null)
                    {
                        ds.Remove(itemToRemove);
                        Application["SanPhamList"] = ds;
                    }

                    Application.UnLock();

                    LoadData();
                    break;

                case "ViewProduct":
                    Response.Redirect("TrangChiTiet.aspx?id=" + maSP);
                    break;
            }
        }
    }
}
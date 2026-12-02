using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebBanSach; // Đảm bảo using namespace chứa Class User

namespace WebBanSach
{
    public partial class TrangDanhSachNguoiDK : System.Web.UI.Page
    {
        private List<User> UserList
        {
            get { return Application["UserList"] as List<User>; }
            set { Application["UserList"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var currentUser = Session["CurrentUser"] as User;
            if (currentUser == null || currentUser.Role != "admin")
            {
                Response.Redirect("TrangDangNhap.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadData();
            }
        }

        private void LoadData()
        {
            var userList = this.UserList;

            if (userList != null && userList.Any())
            {
                foreach (var u in userList.Where(u => string.IsNullOrEmpty(u.Role)))
                {
                    u.Role = "user";
                }

                gvUsers.DataSource = userList;
                gvUsers.DataBind();

                int count = userList.Count;
                lblStatus.Text = $"Hiện có <b>{count}</b> người dùng trong hệ thống.";
            }
            else
            {
                lblStatus.Text = "Hiện chưa có người dùng nào trong hệ thống.";
            }
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string username = e.CommandArgument.ToString();

            switch (e.CommandName)
            {
                case "EditUser":
                    Response.Redirect("SuaNguoiDung.aspx?username=" + username);
                    break;

                case "DeleteUser":
                    DeleteUser(username);
                    break;
            }
        }

        private void DeleteUser(string usernameToDelete)
        {
            var currentUser = Session["CurrentUser"] as User;
            if (currentUser != null && currentUser.Username == usernameToDelete)
            {
                lblStatus.Text = "Không thể xóa tài khoản admin đang đăng nhập!";
                return;
            }

            Application.Lock();
            var userList = this.UserList;
            User userToRemove = userList.FirstOrDefault(u => u.Username == usernameToDelete);

            if (userToRemove != null)
            {
                userList.Remove(userToRemove);
                this.UserList = userList;
                lblStatus.Text = $"Đã xóa người dùng: {usernameToDelete}";
            }
            Application.UnLock();

            LoadData();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Response.Redirect("ThemNguoiDung.aspx");
        }
    }
}
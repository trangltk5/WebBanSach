<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="TrangDangNhap.aspx.cs" Inherits="WebBanSach.TrangDangNhap" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <div class="taotk-container">
        <h2>Đăng Nhập</h2>

        <asp:HiddenField ID="hdnReturnUrl" runat="server" />

        <asp:Label ID="lblTenDangNhap" runat="server" CssClass="field-label"
            AssociatedControlID="txtTenDangNhap" Text="Tên đăng nhập"></asp:Label>
        <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="input" placeholder="Nhập tên đăng nhập"></asp:TextBox>

        <asp:Label ID="lblMatKhau" runat="server" CssClass="field-label"
            AssociatedControlID="txtMatKhau" Text="Mật khẩu"></asp:Label>
        <asp:TextBox ID="txtMatKhau" runat="server" CssClass="input" TextMode="Password" placeholder="Nhập mật khẩu"></asp:TextBox>

        <div class="remember-forgot">
            <label class="remember">
                <asp:CheckBox ID="chkRemember" runat="server" /> Ghi nhớ mật khẩu
            </label>
            <a href="QuenMatKhau.aspx">Quên mật khẩu?</a>
        </div>

        <asp:Button ID="btnDangNhap" runat="server" CssClass="btn-taotk" Text="Đăng Nhập" OnClick="btnDangNhap_Click" />

        <div class="lienket">
            Chưa có tài khoản? <a href="TrangDangKy.aspx">Đăng ký</a>
        </div>
    </div>

    <script>
        (function () {
            var btn = document.getElementById("<%= btnDangNhap.ClientID %>");
            var user = document.getElementById("<%= txtTenDangNhap.ClientID %>");
            var pass = document.getElementById("<%= txtMatKhau.ClientID %>");

            function clearError(el) {
                el.classList.remove("error", "shake");
                if (el.getAttribute("data-default-placeholder")) {
                    el.placeholder = el.getAttribute("data-default-placeholder");
                }
            }
            user.setAttribute("data-default-placeholder", user.placeholder || "");
            pass.setAttribute("data-default-placeholder", pass.placeholder || "");
            user.addEventListener("input", function () { clearError(user); });
            pass.addEventListener("input", function () { clearError(pass); });

            btn.addEventListener("click", function (e) {
                clearError(user); clearError(pass);
                var hasError = false;
                if (user.value.trim() === "") {
                    user.classList.add("error", "shake");
                    user.placeholder = "⚠ Vui lòng nhập tên đăng nhập";
                    hasError = true;
                }
                if (pass.value.trim() === "") {
                    pass.classList.add("error", "shake");
                    pass.placeholder = "⚠ Vui lòng nhập mật khẩu";
                    hasError = true;
                }
                if (hasError) {
                    e.preventDefault();
                    setTimeout(function () { user.classList.remove("shake"); pass.classList.remove("shake"); }, 300);
                }
            });
        })();
    </script>
</asp:Content>
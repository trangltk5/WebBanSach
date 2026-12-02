<%@ Page Title="Đăng Ký Tài Khoản" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="TrangDangKy.aspx.cs" Inherits="WebBanSach.TrangDangKy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="taotk-container">
        <h2>Đăng ký tài khoản</h2>

        <asp:Label ID="lblMsg" runat="server" CssClass="msg-label" Visible="false"></asp:Label>

        <asp:Label ID="lblTenDangNhap" runat="server" CssClass="field-label"
            AssociatedControlID="txtTenDangNhap" Text="Tên đăng nhập"></asp:Label>
        <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="input" placeholder="Nhập tên đăng nhập"></asp:TextBox>

        <%-- Nhãn Email (Sửa lỗi nhầm lẫn nhãn) --%>
        <asp:Label ID="lblEmail" runat="server" CssClass="field-label"
            AssociatedControlID="txtEmail" Text="Email"></asp:Label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="input" TextMode="Email" placeholder="Nhập email của bạn"></asp:TextBox>

        <asp:Label ID="lblMatKhau" runat="server" CssClass="field-label"
            AssociatedControlID="txtMatKhau" Text="Mật khẩu"></asp:Label>
        <asp:TextBox ID="txtMatKhau" runat="server" CssClass="input" TextMode="Password" placeholder="Nhập mật khẩu"></asp:TextBox>

        <asp:Label ID="lblNhapLai" runat="server" CssClass="field-label"
            AssociatedControlID="txtNhapLai" Text="Nhập lại mật khẩu"></asp:Label>
        <asp:TextBox ID="txtNhapLai" runat="server" CssClass="input" TextMode="Password" placeholder="Nhập lại mật khẩu"></asp:TextBox>

        <%-- ✅ THÊM MỚI: Ô nhập số điện thoại --%>
        <asp:Label ID="lblPhone" runat="server" CssClass="field-label"
            AssociatedControlID="txtPhone" Text="Số điện thoại"></asp:Label>
        <asp:TextBox ID="txtPhone" runat="server" CssClass="input" placeholder="Nhập số điện thoại (10 số)"></asp:TextBox>
                                            
        <asp:Button ID="btnDangKy" runat="server" CssClass="btn-taotk" Text="Đăng ký" OnClick="btnDangKy_Click" />

        <div class="lienket">
            Bạn đã có tài khoản? <a href="TrangDangNhap.aspx">Đăng nhập</a>
        </div>
    </div>

    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const btn = document.getElementById("<%= btnDangKy.ClientID %>");
            const user = document.getElementById("<%= txtTenDangNhap.ClientID %>");
            const email = document.getElementById("<%= txtEmail.ClientID %>");
            const pass = document.getElementById("<%= txtMatKhau.ClientID %>");
            const confirm = document.getElementById("<%= txtNhapLai.ClientID %>");
            const phone = document.getElementById("<%= txtPhone.ClientID %>"); // ✅ Lấy SĐT

            btn.addEventListener("click", function (e) {
                let hasError = false;

                // Reset các trường
                [user, email, pass, confirm, phone].forEach(i => { // ✅ Thêm phone
                    i.classList.remove("error");
                    i.placeholder = i.getAttribute('placeholder');
                });

                // Validation
                if (user.value.trim() === "") { user.classList.add("error", "shake"); user.placeholder = "⚠ Nhập tên đăng nhập"; hasError = true; }
                if (email.value.trim() === "") { email.classList.add("error", "shake"); email.placeholder = "⚠ Nhập email"; hasError = true; }
                if (pass.value.trim() === "") { pass.classList.add("error", "shake"); pass.placeholder = "⚠ Nhập mật khẩu"; hasError = true; }
                if (confirm.value.trim() === "") { confirm.classList.add("error", "shake"); confirm.placeholder = "⚠ Nhập lại mật khẩu"; hasError = true; }

                // ✅ Kiểm tra SĐT
                const phoneValue = phone.value.trim();
                if (phoneValue === "") {
                    phone.classList.add("error", "shake");
                    phone.placeholder = "⚠ Nhập số điện thoại";
                    hasError = true;
                } else if (phoneValue.length !== 10 || isNaN(phoneValue)) { // Kiểm tra 10 chữ số
                    phone.classList.add("error", "shake");
                    phone.value = "";
                    phone.placeholder = "❌ SĐT phải là 10 chữ số!";
                    hasError = true;
                }

                if (pass.value.trim() !== "" && confirm.value.trim() !== "" && pass.value !== confirm.value) {
                    confirm.classList.add("error", "shake");
                    confirm.placeholder = "❌ Mật khẩu không khớp";
                    hasError = true;
                }

                if (hasError) {
                    e.preventDefault();
                    setTimeout(() => {
                        [user, email, pass, confirm, phone].forEach(i => i.classList.remove("shake")); // ✅ Thêm phone
                    }, 300);
                }
            });
        });
    </script>
</asp:Content>
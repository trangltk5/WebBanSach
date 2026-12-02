<%@ Page Title="Danh Sách Người Dùng" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="TrangDanhSachNguoiDK.aspx.cs" Inherits="WebBanSach.TrangDanhSachNguoiDK" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="breadcrumb">
        <a href="TrangChu.aspx"><i class="fa fa-home"></i> Trang chủ</a> › 
        <a href="QLHeThong.aspx">Quản lý hệ thống</a> › 
        <span>Danh Sách Người Đăng Ký</span>
    </div>

    <section class="admin-content">
        <h2>DANH SÁCH NGƯỜI ĐĂNG KÝ</h2>

        <div class="admin-toolbar">
            <asp:Button ID="btnAdd" runat="server" Text="+ Thêm người dùng" CssClass="add-btn" OnClick="btnAdd_Click" />
        </div>

        <asp:Label ID="lblStatus" runat="server" CssClass="status-text" EnableViewState="false"></asp:Label>

        <asp:GridView ID="gvUsers" runat="server" CssClass="admin-table" 
            AutoGenerateColumns="False"
            OnRowCommand="gvUsers_RowCommand"
            DataKeyNames="Username">
            <Columns>
                <asp:BoundField DataField="Username" HeaderText="Tên đăng nhập" />
                
                <%-- ✅ CỘT MẬT KHẨU (NÊN ĐỂ READONLY HOẶC SỬ DỤNG TEMPLATEFIELD ĐỂ CHE) --%>
                <asp:BoundField DataField="Password" HeaderText="Mật khẩu" /> 
                
                <asp:BoundField DataField="Role" HeaderText="Vai trò" />
                
                <%-- ✅ CỘT SỐ ĐIỆN THOẠI --%>
                <asp:BoundField DataField="Phone" HeaderText="Số điện thoại" /> 

                <asp:TemplateField HeaderText="Hành động">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnEdit" runat="server" CssClass="fa-solid fa-pen edit"
                            CommandName="EditUser" 
                            CommandArgument='<%# Eval("Username") %>'
                            ToolTip="Sửa"></asp:LinkButton>
                        
                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="fa-solid fa-trash delete"
                            CommandName="DeleteUser" 
                            CommandArgument='<%# Eval("Username") %>'
                            OnClientClick="return confirm('Bạn có chắc chắn muốn xóa người dùng này?');"
                            ToolTip="Xóa"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </section>
    
</asp:Content>
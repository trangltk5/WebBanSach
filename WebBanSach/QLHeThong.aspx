<%@ Page Title="Quản Lý Hệ Thống" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="QLHeThong.aspx.cs" Inherits="WebBanSach.QLHeThong" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="dashboard-container">
        <h1 class="dashboard-title">Quản Lý Hệ Thống</h1>
        
        <%-- Label này sẽ hiển thị lời chào từ file .cs --%>
        <asp:Label ID="lblWelcomeAdmin" runat="server" CssClass="dashboard-welcome"></asp:Label>

        <div class="dashboard-menu">
            
            <asp:HyperLink ID="lnkDSNguoiDK" runat="server" NavigateUrl="TrangDanhSachNguoiDK.aspx" CssClass="dashboard-link">
                <i class="fas fa-users"></i> Danh Sách Người Đăng Ký
            </asp:HyperLink>

            <%-- ✅ ĐÂY LÀ 3 LINK ĐÃ SỬA LẠI ĐẦY ĐỦ --%>
            <asp:HyperLink ID="lnkDSSP" runat="server" NavigateUrl="TrangDanhSachSP.aspx" CssClass="dashboard-link">
                <i class="fas fa-boxes"></i> Danh Sách Sản Phẩm
            </asp:HyperLink>

            <asp:HyperLink ID="lnkThemSach" runat="server" NavigateUrl="TrangThemSanPham.aspx" CssClass="dashboard-link">
                <i class="fas fa-plus-circle"></i> Thêm Sách Mới
            </asp:HyperLink>

            <asp:HyperLink ID="lnkQLDonHang" runat="server" NavigateUrl="TrangQuanLyDonHang.aspx" CssClass="dashboard-link">
                <i class="fas fa-plus-circle"></i> Quản Lý Đơn hàng
            </asp:HyperLink>
            
        </div>
    </div>
</asp:Content>
<%@ Page Title="Danh Sách Sản Phẩm" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="TrangDanhSachSP.aspx.cs" Inherits="WebBanSach.TrangDanhSachSP" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="breadcrumb">
        <a href="TrangChu.aspx"><i class="fa fa-home"></i> Trang chủ</a> › 
        <a href="QLHeThong.aspx">Quản lý hệ thống</a> › 
        <span>Danh Sách Sản Phẩm</span>
    </div>

    <section class="admin-content">
        <h2>DANH SÁCH SẢN PHẨM</h2>

        <div class="admin-toolbar">
            <asp:TextBox ID="txtSearch" runat="server" CssClass="search-box" placeholder="Tìm kiếm..." />
            <%-- Giữ nguyên PostBackUrl để khớp với code-behind --%>
            <asp:Button ID="btnAdd" runat="server" Text="+ Thêm sản phẩm" CssClass="add-btn" PostBackUrl="~/TrangThemSanPham.aspx" />
        </div>

        <asp:Label ID="lblProductCount" runat="server" CssClass="status-text"></asp:Label>

        <asp:GridView ID="gvProducts" runat="server" CssClass="admin-table"
            AutoGenerateColumns="False" OnRowCommand="gvProducts_RowCommand"
            DataKeyNames="MaSP">

            <Columns>
                <%-- 1. Mã SP --%>
                <asp:BoundField DataField="MaSP" HeaderText="Mã SP" />
                 
                <%-- 2. Ảnh --%>
                <asp:TemplateField HeaderText="Ảnh">
                    <ItemTemplate>
                        <img src='<%# Eval("HinhAnh") %>' alt="Ảnh sách" style="width:60px;height:auto;border-radius:4px;" />
                    </ItemTemplate>
                </asp:TemplateField>
                 
                <%-- 3. Tên Sách --%>
                <asp:BoundField DataField="TenSP" HeaderText="Tên Sách" />
                <%-- 4. Tác giả --%>
                <asp:BoundField DataField="TacGia" HeaderText="Tác giả" />
                <%-- 5. NXB --%>
                <asp:BoundField DataField="NXB" HeaderText="NXB" />
                <%-- 6. Giá (Sử dụng thuộc tính GiaMoiHienThi để hiển thị VNĐ) --%>
                <asp:BoundField DataField="GiaMoiHienThi" HeaderText="Giá" /> 
                
                <%-- 7. Danh mục (THÊM MỚI theo hình ảnh) --%>
                <asp:BoundField DataField="DanhMuc" HeaderText="Danh mục" />
                <%-- 8. Số lượng (THÊM MỚI theo hình ảnh) --%>
                <asp:BoundField DataField="SoLuong" HeaderText="Số lượng" />
                <%-- 9. Ngày thêm (THÊM MỚI theo hình ảnh) --%>
                <asp:BoundField DataField="NgayThem" HeaderText="Ngày thêm" />
                <%-- 10. Trạng thái (THÊM MỚI theo hình ảnh) --%>
                <asp:BoundField DataField="TrangThai" HeaderText="Trạng thái" />
                 
                <%-- 11. Hành động --%>
                <asp:TemplateField HeaderText="Hành động">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnEdit" runat="server" CssClass="fa-solid fa-pen edit"
                            CommandName="EditProduct" CommandArgument='<%# Eval("MaSP") %>'></asp:LinkButton>
                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="fa-solid fa-trash delete"
                            CommandName="DeleteProduct" CommandArgument='<%# Eval("MaSP") %>'
                            OnClientClick="return confirm('Bạn có chắc muốn xóa sản phẩm này không?');"></asp:LinkButton>

                        <asp:LinkButton ID="btnView" runat="server" CssClass="fa-solid fa-eye view"
                            CommandName="ViewProduct" CommandArgument='<%# Eval("MaSP") %>'></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </section>
</asp:Content>
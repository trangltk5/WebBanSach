<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="DanhSach.aspx.cs" Inherits="WebBanSach.DanhSach" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="main-search-container">
    
    <aside class="filter-box">
        <h3 class="filter-title">Bộ lọc sản phẩm</h3>

        <div class="filter-section">
            <h4>GIÁ</h4>
            <asp:CheckBoxList ID="chkGia" runat="server" RepeatDirection="Vertical">
                <asp:ListItem Text="0đ - 150,000đ" Value="0-150000"></asp:ListItem>
                <asp:ListItem Text="150,000đ - 300,000đ" Value="150000-300000"></asp:ListItem>
                <asp:ListItem Text="300,000đ - 500,000đ" Value="300000-500000"></asp:ListItem>
                <asp:ListItem Text="500,000đ - 700,000đ" Value="500000-700000"></asp:ListItem>
                <asp:ListItem Text="700,000đ trở lên" Value="700000-"></asp:ListItem>
            </asp:CheckBoxList>
        </div>

        <hr />

        <div class="filter-section">
            <h4>NHÀ XUẤT BẢN</h4>
            <asp:CheckBoxList ID="chkNPH" runat="server">
                <%-- Các NXB sẽ được tải tự động từ code-behind --%>
            </asp:CheckBoxList>
        </div>

        <hr />
        
        <div class="filter-actions">
            <asp:Button ID="btnLoc" runat="server" Text="Áp dụng lọc" CssClass="btn-filter" OnClick="btnLoc_Click" />
        </div>

    </aside>

    <section class="search-results">
        <div class="timkiem-container">
            
            <h3>DANH MỤC: <asp:Label ID="lblTenDanhMuc" runat="server" Text="..."></asp:Label></h3>
            <h4>(<asp:Label ID="lblSoKetQua" runat="server" Text="0"></asp:Label> kết quả)</h4>

            <div class="book-grid-results">
                <asp:Repeater ID="rptSach" runat="server" OnItemCommand="rptSach_ItemCommand">
                    <ItemTemplate>
                        <div class="book-item">
                            <a href='TrangChiTiet.aspx?id=<%# Eval("MaSach") %>'>
                                <img src='<%# Eval("AnhBia") %>' alt='<%# Eval("TenSach") %>' />
                            </a>
                            <h4 class="book-title">
                                <a href='TrangChiTiet.aspx?id=<%# Eval("MaSach") %>'>
                                    <%# Eval("TenSach") %>
                                </a>
                            </h4>
                            <p class="book-price"><%# Eval("GiaBan", "{0:N0}") %> VNĐ</p>
                            <asp:LinkButton ID="btnThem" runat="server" 
                                CssClass="them-btn" 
                                CommandName="AddToCart" 
                                CommandArgument='<%# Eval("MaSach") %>'>Thêm vào giỏ</asp:LinkButton>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div class="pagination-container">
                <div class="pagination">
                    <asp:LinkButton ID="btnPrev" runat="server" Text="Trước" OnClick="btnPrev_Click" />
                    <asp:Label ID="lblPage" runat="server" Text="1" />
                    <asp:LinkButton ID="btnNext" runat="server" Text="Sau" OnClick="btnNext_Click" />
                </div>
            </div>
        </div>
    </section>
</div>
</asp:Content>
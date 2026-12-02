<%@ Page Title="Trang Chủ" Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="WebBanSach.TrangChu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="menu">
        <ul>
            <li class="danhmuc"><a href="#"> ☰ DANH MỤC SẢN PHẨM</a></li>
            <li><a href="TrangChu.aspx">Trang chủ</a></li>
            <li><a href="GioiThieu.aspx">Giới thiệu</a></li>
            <li><a href="TinTuc.aspx">Tin tức</a></li>
            <li><a href="LienHe.aspx">Liên hệ</a></li>
        </ul>
    </div>
    <div class="main-layout">
    <div class="danhmuc-box">
        <ul>
            <li><a href="TrangDanhSach.aspx?danhmuc=Sách Kinh Tế">📊 Sách Kinh Tế</a></li>
            <li><a href="TrangDanhSach.aspx?danhmuc=Sách Văn Học">📖 Sách Văn Học</a></li>
            <li><a href="TrangDanhSach.aspx?danhmuc=Sách Thiếu Nhi">👧 Sách Thiếu Nhi</a></li>
            <li><a href="TrangDanhSach.aspx?danhmuc=Kỹ Năng Sống">💡 Kỹ Năng Sống</a></li>
            
            <li><a href="TrangDanhSach.aspx?danhmuc=Sách Ngoại Ngữ">🌏 Sách Ngoại Ngữ</a></li>
            
            <li><a href="TrangDanhSach.aspx?danhmuc=Tiểu Thuyết">📘 Tiểu Thuyết</a></li>
            <li><a href="TrangDanhSach.aspx?danhmuc=Giáo Khoa - Giáo Trình">📚 Giáo Khoa - Giáo Trình</a></li>
            <li><a href="TrangDanhSach.aspx?danhmuc=Tâm Lý - Hôn Nhân">💕 Tâm Lý - Hôn Nhân</a></li>
            <li><a href="TrangDanhSach.aspx?danhmuc=Sách Khuyến Mãi">🎁 Sách Khuyến Mãi</a></li>
            
            <li><a href="TrangDanhSach.aspx?danhmuc=Sách Mới">🆕 Sách Mới</a></li>
            <li><a href="TrangDanhSach.aspx?danhmuc=Review Sách">⭐ Review Sách</a></li>
        </ul>
    </div>
    
        <div class="banner-container">
            <img src="Image/banner1.jpg" class="active" alt="Banner 1">
            <img src="Image/banner2.jpg" alt="Banner 2">
            <img src="Image/banner3.jpg" alt="Banner 3">
            <img src="Image/Banner4.jpg" alt="Banner 4">
        </div>
    </div>
    
   <div class="book-section">
    <h3>SÁCH MỚI NỔI BẬT</h3>
    <div class="book-slider-container">
        
        <button type="button" class="scroll-btn left" onclick="scrollBooks('bookGridNoiBat', -1); return false;">&#10094;</button>

        <div class="book-grid" id="bookGridNoiBat">
            <asp:Repeater ID="rptSachNoiBat" runat="server" OnItemCommand="rptSach_ItemCommand">
                <ItemTemplate>
                    <div class="book-item">
                        
                        <a href="TrangChiTiet.aspx?id=<%# Eval("MaSP") %>">
                            <img src="<%# Eval("HinhAnh") %>" alt="<%# Eval("TenSP") %>">
                        </a>
                        
                        <h4 class="book-title">
                            <a href="TrangChiTiet.aspx?id=<%# Eval("MaSP") %>"><%# Eval("TenSP") %></a>
                        </h4>
                        <p class="book-price">
                            <%# (double)Eval("GiaCu") > 0.0 ? string.Format("<span class=\"old-price\">{0:N0}đ</span> <span class=\"new-price\">{1:N0}đ</span>", Eval("GiaCu"), Eval("GiaMoi")) : Eval("GiaMoiHienThi") %>
                        </p>
                        <asp:LinkButton ID="btnThemVaoGio" runat="server"
                            CssClass="them-btn"
                            CommandName="ThemGioHang"
                            CommandArgument='<%# Eval("MaSP") %>'>
                            Thêm vào giỏ
                        </asp:LinkButton>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        
        <button type="button" class="scroll-btn right" onclick="scrollBooks('bookGridNoiBat', 1); return false;">&#10095;</button>
    </div>
    
    <h3>SÁCH KHUYẾN MÃI</h3>
    <div class="book-slider-container">
        <button type="button" class="scroll-btn left" onclick="scrollBooks('bookGridKM', -1); return false;">&#10094;</button>

        <div class="book-grid" id="bookGridKM">
            <asp:Repeater ID="rptSachKhuyenMai" runat="server" OnItemCommand="rptSach_ItemCommand">
                <ItemTemplate>
                    <div class="book-item">
                        <%-- Badge giảm giá --%>
                        <%# (double)Eval("GiaCu") > 0.0 ? "<div class='discount-badge'>-" + string.Format("{0:0}%", (1 - ((double)Eval("GiaMoi") / (double)Eval("GiaCu"))) * 100) + "</div>" : "" %>
                        
                        <a href="TrangChiTiet.aspx?id=<%# Eval("MaSP") %>">
                            <img src="<%# Eval("HinhAnh") %>" alt="<%# Eval("TenSP") %>">
                        </a>
                        
                        <h4 class="book-title">
                            <a href="TrangChiTiet.aspx?id=<%# Eval("MaSP") %>"><%# Eval("TenSP") %></a>
                        </h4>
                        <div class="book-price">
                            <%# (double)Eval("GiaCu") > 0.0 ? string.Format("<span class=\"old-price\">{0:N0}đ</span> <span class=\"new-price\">{1:N0}đ</span>", Eval("GiaCu"), Eval("GiaMoi")) : Eval("GiaMoiHienThi") %>
                        </div>
                        <asp:LinkButton ID="btnThemVaoGio" runat="server"
                            CssClass="them-btn"
                            CommandName="ThemGioHang"
                            CommandArgument='<%# Eval("MaSP") %>'>
                            Thêm vào giỏ
                        </asp:LinkButton>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <button type="button" class="scroll-btn right" onclick="scrollBooks('bookGridKM', 1); return false;">&#10095;</button>
    </div>

    <h3>SÁCH THIẾU NHI</h3>
    <div class="book-slider-container">
        <button type="button" class="scroll-btn left" onclick="scrollBooks('bookGridThieuNhi', -1); return false;">&#10094;</button>

        <div class="book-grid" id="bookGridThieuNhi">
            <asp:Repeater ID="rptSachThieuNhi" runat="server" OnItemCommand="rptSach_ItemCommand">
                <ItemTemplate>
                     <div class="book-item">
                        
                        <a href="TrangChiTiet.aspx?id=<%# Eval("MaSP") %>">
                            <img src="<%# Eval("HinhAnh") %>" alt="<%# Eval("TenSP") %>">
                        </a>
                        
                        <h4 class="book-title">
                            <a href="TrangChiTiet.aspx?id=<%# Eval("MaSP") %>"><%# Eval("TenSP") %></a>
                        </h4>
                        <p class="book-price">
                            <%# Eval("GiaMoiHienThi") %>
                        </p>
                        <asp:LinkButton ID="btnThemVaoGio" runat="server"
                            CssClass="them-btn"
                            CommandName="ThemGioHang"
                            CommandArgument='<%# Eval("MaSP") %>'>
                            Thêm vào giỏ
                        </asp:LinkButton>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <button type="button" class="scroll-btn right" onclick="scrollBooks('bookGridThieuNhi', 1); return false;">&#10095;</button>
    </div>
</div>
<script>
    function scrollBooks(gridId, direction) {
        const grid = document.getElementById(gridId);
        if (!grid) return;

        const firstItem = grid.querySelector(".book-item");
        if (!firstItem) return;

        const itemWidth = firstItem.offsetWidth + 25; // 25 là gap
        grid.scrollBy({ left: direction * itemWidth, behavior: "smooth" });
    }
</script>
</asp:Content>
<%@ Page Title="Chi Tiết Sách" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true"
    CodeBehind="TrangChiTiet.aspx.cs" Inherits="WebBanSach.TrangChiTiet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="breadcrumb">
        <a href="TrangChu.aspx"><i class="fa fa-home"></i> Trang chủ</a> ›
        <asp:Label ID="lblBreadcrumbTenSach" runat="server" Text="Chi Tiết Sách" />
    </div>

    <div class="main-product-container">
        <div class="product-grid">
            <div class="product-main-content">
                <div class="thongtinsp-box">
                    <div class="product-image">
                        <asp:Image ID="imgAnhChinh" runat="server" CssClass="anhchinh" AlternateText="Ảnh Chính" />
                        <div class="anhphu">
                            <asp:Literal ID="ltAnhPhu" runat="server" />
                        </div>
                    </div>

                    <div class="product-details">
                        <h1 class="tensp"><asp:Label ID="lblTenSach" runat="server" /></h1>
                        
                        <p class="tg">
                            <strong>Tác giả:</strong> <asp:Label ID="lblTacGia" runat="server" /> | 
                            <strong>NXB:</strong> <asp:Label ID="lblNXB" runat="server" />
                        </p>
                        
                        <p class="ma"><strong>ISBN:</strong> 8935252029479</p>
                        
                        <p class="thongtinsp"><asp:Label ID="lblMoTaNgan" runat="server" /></p>

                        <p><strong>Kích thước:</strong> 14 x 20.5 cm</p>
                        <p><strong>Số trang:</strong> 330 | <strong>Loại bìa:</strong> Bìa mềm</p>
                        <p><strong>Trọng lượng:</strong> 350g</p>
                        <p class="extra-info">
                            ✔ Sách mới 100% – Bọc nilon chống trầy | 🚚 Giao hàng miễn phí từ 200.000đ
                        </p>
                        <div class="book-rating">
                            ⭐⭐⭐⭐☆ (4.5/5) – 128 lượt đánh giá
                        </div>

                        <div class="price-box">
                            <span class="giaCu"><asp:Label ID="lblGiaCu" runat="server" /></span>
                            <span class="giaHT"><asp:Label ID="lblGiaMoi" runat="server" /></span>
                        </div>

                        <div class="quantity">
                            <button class="qty-btn minus" type="button" onclick="changeQuantity(-1)">-</button>
                            <input type="text" id="txtSoLuong" runat="server" class="qty-input" value="1" />
                            <button class="qty-btn plus" type="button" onclick="changeQuantity(1)">+</button>
                        </div>
                        
                        <div class="action-buttons">
                            <asp:Button ID="btnThemVaoGio" runat="server" CssClass="add-btn" Text="Thêm vào giỏ" OnClick="btnThemVaoGio_Click" />
                            <asp:Button ID="btnMuaNgay" runat="server" CssClass="buy-btn" Text="Mua ngay" OnClick="btnMuaNgay_Click" />
                        </div>
                        
                        <asp:Label ID="lblThongBao" runat="server" CssClass="success-message" Visible="false" />
                    </div>
                </div>

                <div class="gioithieu">
                    <h2 class="section-title">GIỚI THIỆU SÁCH</h2>
                    <div class="content">
                        <asp:Literal ID="ltGioiThieu" runat="server"></asp:Literal>
                    </div>
                </div>
            </div>

            <div class="product-sidebar">
                <div class="sidebar-box dv">
                    <h3 class="sidebar-title">DỊCH VỤ CỦA BOOKSTORE</h3>
                    <ul>
                        <li><span class="icon">✓</span> Đảm bảo 100% sách chính hãng</li>
                        <li><span class="icon">✓</span> Hỗ trợ đổi trả trong 7 ngày</li>
                        <li><span class="icon">✓</span> Miễn phí giao hàng (Đơn hàng > 200K)</li>
                        <li><span class="icon">✓</span> <b>Hotline:</b> 1111111111</li>
                    </ul>
                </div>
                <div class="sidebar-box product-highlight">
                    <h3 class="sidebar-title">SÁCH BÁN CHẠY</h3>
                    <div class="highlight-list">
                        <asp:Repeater ID="rptSachBanChay" runat="server">
                            <ItemTemplate>
                                <div class="highlight-item">
                                    <img src='<%# Eval("HinhAnh") %>' alt='<%# Eval("TenSP") %>' />
                                    <div class="item-details">
                                        <h4 class="book-title"><a href='TrangChiTiet.aspx?id=<%# Eval("MaSP") %>'><%# Eval("TenSP") %></a></h4>
                                        <p class="item-price"><%# Eval("GiaMoiHienThi") %></p>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>  
        </div>  
        
        <div class="sp-cungdm">
            <h2 class="section-title">GỢI Ý SẢN PHẨM</h2>
            <div class="book-slider-container">
                <button type="button" class="scroll-btn left" onclick="scrollBooks('<%= bookGridSPCungDM.ClientID %>', -1)">&#10094;</button>

                <div class="book-grid" id="bookGridSPCungDM" runat="server">
                    <asp:Repeater ID="rptSanPhamCungDanhMuc" runat="server" OnItemCommand="rptGoiY_ItemCommand">
                        <ItemTemplate>
                            <div class="book-item">
                                <img src="<%# Eval("HinhAnh") %>" alt="<%# Eval("TenSP") %>" />
                                <h4 class="book-title"><%# Eval("TenSP") %></h4>
                                <p class="book-price">
                                    <%# (double)Eval("GiaCu") > 0.0 ? string.Format("<span class=\"old-price\">{0:N0}đ</span> <span class=\"new-price\">{1:N0}đ</span>", Eval("GiaCu"), Eval("GiaMoi")) : Eval("GiaMoiHienThi") %>
                                </p>
                                <asp:LinkButton ID="btnThemGoiY" runat="server" 
                                    CommandName="AddToCart" 
                                    CommandArgument='<%# Eval("MaSP") %>' 
                                    CssClass="them-btn">
                                    Thêm vào giỏ
                                </asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <button type="button" class="scroll-btn right" onclick="scrollBooks('<%= bookGridSPCungDM.ClientID %>', 1)">&#10095;</button>
            </div>
        </div>
        
        <script>
            function scrollBooks(gridId, direction) {
                const grid = document.getElementById(gridId);
                if (!grid) return;
                const firstItem = grid.querySelector(".book-item");
                if (!firstItem) return;
                const itemWidth = firstItem.offsetWidth + 25; 
                grid.scrollBy({ left: direction * itemWidth, behavior: "smooth" });
            }
            function changeQuantity(change) {
                const input = document.getElementById('<%= txtSoLuong.ClientID %>');
                let currentVal = parseInt(input.value);
                if (isNaN(currentVal)) currentVal = 1;
                let newVal = currentVal + change;
                if (newVal < 1) newVal = 1;
                input.value = newVal;
            }
            function setMainImage(imgUrl) {
                document.getElementById('<%= imgAnhChinh.ClientID %>').src = imgUrl;
            }
        </script>
    </div>
    
</asp:Content>
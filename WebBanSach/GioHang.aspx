<%@ Page Title="Giỏ hàng" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" 
    CodeBehind="GioHang.aspx.cs" Inherits="WebBanSach.GioHang" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="breadcrumb">
        <a href="TrangChu.aspx"><i class="fa fa-home"></i> Trang chủ</a> › 
        <span>Giỏ hàng</span>
    </div>

   
    <div class="cart-container">
        <h1>Giỏ Hàng Của Bạn</h1>

        <%-- Thông báo khi giỏ hàng trống --%>
        <asp:Label ID="lblMessage" runat="server" Font-Bold="true"
                   Style="display: block; margin: 15px 0; color: #333;"></asp:Label>
        
        <%-- Nút quay về khi giỏ hàng trống --%>
        <asp:Button ID="btnQuayVeTrangChu" 
            runat="server" 
            Text="⬅ Dạo một vòng" 
            CssClass="btn-back-home" 
            OnClick="btnQuayVeTrangChu_Click" 
            Visible="false" />

        <%-- Bảng hiển thị giỏ hàng --%>
        <asp:GridView ID="gvGioHang" runat="server" AutoGenerateColumns="false"
            CssClass="grid-view" GridLines="None" CellPadding="10"
            OnRowCommand="gvGioHang_RowCommand"
            DataKeyNames="MaSP">

            <Columns>
                <%-- Cột ảnh --%>
                <asp:TemplateField HeaderText="Ảnh" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Image ID="imgSP" runat="server" ImageUrl='<%# Eval("HinhAnh") %>' AlternateText="Ảnh sản phẩm" />
                    </ItemTemplate>
                </asp:TemplateField>

                <%-- Tên sản phẩm --%>
                <asp:BoundField HeaderText="Tên Sản phẩm" DataField="TenSP" />

                <%-- Giá --%>
                <asp:BoundField HeaderText="Giá" DataField="Gia"
                    DataFormatString="{0:N0}₫"
                    ItemStyle-CssClass="price" />

                <%-- Số lượng (DESIGN MỚI) --%>
                <asp:TemplateField HeaderText="Số lượng" ItemStyle-CssClass="quantity">
                    <ItemTemplate>
                        <asp:Button ID="btnTru" runat="server" 
                            Text="-" 
                            CssClass="qty-btn minus" 
                            CommandName="Tru"
                            CommandArgument='<%# Eval("MaSP") %>'
                            CausesValidation="false" />
                        
                        <span class="qty-text"><%# Eval("SoLuong") %></span>
                        
                        <asp:Button ID="btnCong" runat="server" 
                            Text="+" 
                            CssClass="qty-btn plus" 
                            CommandName="Cong"
                            CommandArgument='<%# Eval("MaSP") %>'
                            CausesValidation="false" />
                    </ItemTemplate>
                </asp:TemplateField>

                <%-- Thành tiền --%>
                <asp:BoundField HeaderText="Thành tiền" DataField="ThanhTien"
                    DataFormatString="{0:N0}₫"
                    ItemStyle-CssClass="subtotal" />

                <%-- Xóa --%>
                <asp:TemplateField HeaderText="Xóa" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbtXoa" runat="server" Text="Xóa"
                                        CssClass="delete-link"
                                        CommandName="Xoa"
                                        CommandArgument='<%# Eval("MaSP") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <%-- Khu vực tổng tiền và thanh toán --%>
        <div class="total-section" ID="divTotalSection" runat="server">
            <asp:Label ID="lblTongCong" runat="server" Text="Tổng cộng: 0₫"></asp:Label><br />
            <asp:Button ID="btnThanhToan" runat="server" Text="Tiến hành Thanh toán"
                        CssClass="checkout-button" OnClick="btnThanhToan_Click" />
        </div>
    </div>
</asp:Content>
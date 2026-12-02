<%@ Page Title="Thanh Toán" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ThanhToan.aspx.cs" Inherits="WebBanSach.ThanhToan" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
     <div class="breadcrumb">
        <a href="TrangChu.aspx"><i class="fa fa-home"></i> Trang chủ</a> › 
        <a href="GioHang.aspx">Giỏ Hàng</a> › 
        <span>Thanh Toán</span>
    </div>

<div class="checkout-container">
    <div class="checkout-left">
        <h2>Thông tin giao hàng</h2>
        <div class="shipping-info">
            <label>Họ và tên</label>
            <asp:TextBox ID="txtName" runat="server" CssClass="input-box" />

            <label>Số điện thoại</label>
            <asp:TextBox ID="txtPhone" runat="server" CssClass="input-box" />

            <label>Địa chỉ</label>
            <asp:TextBox ID="txtAddress" runat="server" CssClass="input-box" />
           </div>

        <h3>Phương thức vận chuyển</h3>
        <div class="shipping-method">
            <i class="fa-solid fa-box"></i>
            <span>Vui lòng chọn tỉnh / thành để có danh sách phương thức vận chuyển.</span>
        </div>

        <h3>Phương thức thanh toán</h3>
        <div class="payment-methods">
            <label><input type="radio" name="payment" checked /> Thanh toán khi giao hàng (COD)</label><br />
            <label><input type="radio" name="payment" /> Chuyển khoản qua ngân hàng</label><br />
            <label><input type="radio" name="payment" /> Thẻ ATM nội địa qua OnePay</label><br />
            <label><input type="radio" name="payment" /> Thẻ Visa/Master/JCB/Amex qua OnePay</label><br />
            <label><input type="radio" name="payment" /> Ví MoMo</label>
        </div>

       <asp:Label ID="lblThongBaoLoi" runat="server" CssClass="error-message" Visible="false"></asp:Label>
        
       <asp:Button ID="btnOrder" runat="server" Text="Hoàn tất đơn hàng" CssClass="btn-submit" OnClick="btnThanhToan_Click" />

    </div>

   <div class="checkout-right">
    <h3>Đơn hàng của bạn</h3>

    <asp:Repeater ID="rptDonHang" runat="server">
    <ItemTemplate>
        <div class="cart-item">
            <img src='<%# Eval("HinhAnh") %>' alt="Ảnh sản phẩm" class="book-img" />

            <div class="item-info">
                <p class="book-name"><%# Eval("TenSP") %></p>
                <p class="book-detail">
                    <%# String.Format("{0:N0}đ", Eval("Gia")) %> × <%# Eval("SoLuong") %>
                </p>
            </div>

            <div class="item-price">
                <p><%# String.Format("{0:N0}đ", Eval("ThanhTien")) %></p>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>


    <div class="discount-box">
        <input type="text" placeholder="Mã giảm giá" class="discount-input" />
        <button class="discount-btn">Sử dụng</button>
    </div>

    <div class="summary">
        <p><span>Tạm tính:</span> <span><asp:Label ID="lblTamTinh" runat="server" Text="0đ" /></span></p>
        
        <%-- Sửa: Thay thế "—" bằng Label để C# có thể cập nhật --%>
        <p><span>Phí vận chuyển:</span> <span><asp:Label ID="lblPhiVanChuyen" runat="server" Text="—" /></span></p>
        
        <hr />
        <p class="total"><span>Tổng cộng:</span> <span><asp:Label ID="lblTongTien" runat="server" Text="0đ" /></span></p>
    </div>
</div>


    </div>

</asp:Content>
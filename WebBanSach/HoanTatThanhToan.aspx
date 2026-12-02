<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="HoanTatThanhToan.aspx.cs" Inherits="WebBanSach.HoanTatThanhToan" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="~/Content/HoanTatThanhToan.css" rel="stylesheet" />
    <div class="container">
        <div class="card">
            <div class="card-header">
                <div class="badge"><div class="check">✓</div></div>
                <div>
                    <h1>Thanh toán thành công</h1>
                    <p class="lead">Cảm ơn bạn — đơn hàng đã được ghi nhận.</p>
                </div>
            </div>

            <div class="order-info">
                <div class="summary">
                    <h3>Thông tin đơn hàng</h3>
                    <div class="line"><div>Mã đơn hàng</div><div><asp:Label ID="lblMaDonHang" runat="server" /></div></div>
                    <div class="line"><div>Người mua</div><div><asp:Label ID="lblNguoiMua" runat="server" /></div></div>
                    <div class="line"><div>Ngày đặt</div><div><asp:Label ID="lblNgayDat" runat="server" /></div></div>

                    <div style="margin-top:12px">
                        <div class="line"><div>Tổng số sản phẩm</div><div><asp:Label ID="lblTongSP" runat="server" /></div></div>
                        <div class="line"><div>Thành tiền tạm tính</div><div><asp:Label ID="lblTamTinh" runat="server" /></div></div>
                        <div class="line"><div>Phí vận chuyển</div><div><asp:Label ID="lblVanChuyen" runat="server" /></div></div>
                    </div>

                    <div class="totals">
                        <div>Thanh toán</div>
                        <div class="amount"><asp:Label ID="lblTongTien" runat="server" /></div>
                    </div>

                    <div class="btns">
                        <asp:Button ID="btnIn" runat="server" Text="In hóa đơn" CssClass="btn btn-primary" OnClientClick="window.print(); return false;" />
                        <asp:Button ID="btnTiepTuc" runat="server" Text="Tiếp tục mua sắm" CssClass="btn btn-ghost" PostBackUrl="~/TrangChu.aspx" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

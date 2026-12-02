<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="LienHe.aspx.cs" Inherits="WebBanSach.LienHe" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
        <!-- BREADCRUMB -->
<div class="breadcrumb">
    <a href="TrangChu.aspx"><i class="fa fa-home"></i> Trang chủ</a> › 
    <span>Liên Hệ</span>
</div>
     <!-- Nội dung trang liên hệ -->
    <div class="lienHe-container">
        <h2>Liên hệ với BOOKSTORE</h2>
        <p>Nếu bạn có bất kỳ thắc mắc nào, hãy gửi thông tin cho chúng tôi qua biểu mẫu dưới đây hoặc liên hệ trực tiếp.</p>

        <div class="lienHe-content">
            <!-- Form liên hệ -->
            <div class="formLienHe">
                <asp:Label ID="lblThongBao" runat="server" ForeColor="Green"></asp:Label>
                <br />

                <asp:Label AssociatedControlID="txtHoTen" runat="server" Text="Họ và tên:" />
                <asp:TextBox ID="txtHoTen" runat="server" CssClass="input-text" required="required"></asp:TextBox>

                <asp:Label AssociatedControlID="txtEmail" runat="server" Text="Email:" />
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="input-text" required="required"></asp:TextBox>

                <asp:Label AssociatedControlID="txtNoiDung" runat="server" Text="Nội dung:" />
                <asp:TextBox ID="txtNoiDung" runat="server" TextMode="MultiLine" Rows="5" CssClass="input-text" required="required"></asp:TextBox>

                <br />
                <asp:Button ID="btnGui" runat="server" Text="Gửi liên hệ" CssClass="btnGui" OnClick="btnGui_Click" />
            </div>





            <!-- Thông tin liên hệ -->
            <div class="thongTinLienHe">
                <h3>Thông tin liên hệ</h3>
                <p><strong>Địa chỉ:</strong> 532 Lũy Bán Bích, Phường Tân Phú, TP. Hồ Chí Minh</p>
                <p><strong>Điện thoại:</strong> 1111111111</p>
                <p><strong>Email:</strong> support@evora.vn</p>
                <p><strong>Giờ làm việc:</strong> 8:00 - 21:00 (T2 - CN)</p>
            </div>
        </div>
    </div>
</asp:Content>

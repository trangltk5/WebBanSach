<%@ Page Title="Quản lý Đơn hàng" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="TrangQuanLyDonHang.aspx.cs" Inherits="WebBanSach.TrangQuanLyDonHang" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<style>
    /* CSS cho trang quản lý đơn hàng */
    .order-container { padding: 30px; max-width: 1100px; margin: 0 auto; font-family: 'Segoe UI', sans-serif; }
    .order-title { color: #333; font-size: 28px; font-weight: 700; margin-bottom: 25px; border-bottom: 2px solid #eee; padding-bottom: 10px; }
    .order-table { width: 100%; border-collapse: collapse; background: #fff; box-shadow: 0 4px 8px rgba(0,0,0,0.05); border-radius: 8px; overflow: hidden; }
    .order-table th, .order-table td { padding: 12px 15px; text-align: left; border-bottom: 1px solid #f0f0f0; }
    .order-table th { background: #f8f8f8; font-weight: 600; color: #555; }
    .order-table tbody tr:hover { background-color: #f5f5f5; }
    
    /* Style cho Status */
    .status { display: inline-block; padding: 4px 10px; border-radius: 12px; font-size: 13px; font-weight: 500; }
    .status.pending { background: #fff3cd; color: #856404; border: 1px solid #ffeeba; }
    .status.shipping { background: #d1ecf1; color: #007086; border: 1px solid #bee5eb; }
    .status.done { background: #d4edda; color: #155724; border: 1px solid #c3e6cb; }
    .status.cancel { background: #f8d7da; color: #721c24; border: 1px solid #f5c6cb; }

    /* Style cho Action Buttons */
    .btn-icon { background: none; border: none; cursor: pointer; color: #777; margin: 0 5px; font-size: 16px; transition: color 0.2s; }
    .btn-icon:hover { color: #3498db; }
    .btn-icon.delete:hover { color: #e74c3c; }

    /* Summary */
    .order-summary { margin-top: 20px; padding: 15px; border-top: 2px solid #ddd; font-size: 16px; font-weight: 500; color: #333; }
    .order-summary b { font-weight: 700; color: #cf2323; }
    .breadcrumb { margin-bottom: 15px; }
</style>

<div class="breadcrumb">
    <a href="TrangChu.aspx"><i class="fa fa-home"></i> Trang chủ</a> › 
    <a href="QLHeThong.aspx">Quản lý hệ thống</a> › 
    <span>Quản lý đơn hàng</span>
</div>
 
<div class="order-container">
    <h2 class="order-title">📦 Quản lý đơn hàng</h2>

    <table class="order-table">
        <thead>
            <tr>
                <th>Mã đơn hàng</th>
                <th>Người mua</th>
                <th>Ngày đặt</th>
                <th>Tổng tiền</th>
                <th>Trạng thái</th>
                <th>Thao tác</th>
            </tr>
        </thead>
        <tbody>
            <asp:Repeater ID="rptOrders" runat="server" OnItemCommand="rptOrders_ItemCommand"> 
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("OrderCode") %></td>
                        <td><%# Eval("Buyer") %></td>
                        <td><%# Eval("CreatedDate", "{0:dd/MM/yyyy}") %></td>
                        <td><%# String.Format("{0:N0}đ", Eval("Total")) %></td>
                        <td>
                            <span class='status <%# GetStatusClass(Eval("Status").ToString()) %>'>
                                <%# Eval("Status") %>
                            </span>
                        </td>
                        <td>
                            <%-- ✅ SỬ DỤNG LINKBUTTON ĐỂ XỬ LÝ SỰ KIỆN PHÍA SERVER --%>
                            <asp:LinkButton ID="btnView" runat="server" CssClass="btn-icon view" 
                                CommandName="ViewDetail" CommandArgument='<%# Eval("OrderCode") %>' 
                                title="Xem chi tiết">
                                <i class="fa fa-eye"></i>
                            </asp:LinkButton>
                            
                            <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn-icon delete" 
                                CommandName="DeleteOrder" CommandArgument='<%# Eval("OrderCode") %>' 
                                OnClientClick="return confirm('Bạn có chắc chắn muốn xóa đơn hàng này?');" 
                                title="Xóa đơn">
                                <i class="fa fa-trash"></i>
                            </asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </tbody>
    </table>

    <div class="order-summary">
        Tổng số đơn hàng: <asp:Label ID="lblCount" runat="server">0</asp:Label> |
        Tổng doanh thu đã hoàn thành: <b><asp:Label ID="lblTotalAmount" runat="server">0đ</asp:Label></b>
    </div>
</div>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" />
</asp:Content>

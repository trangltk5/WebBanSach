<%@ Page Title="Thêm Sản Phẩm Mới" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="TrangThemSanPham.aspx.cs" Inherits="WebBanSach.TrangThemSanPham" ValidateRequest="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <style>
        /* CSS CỘT DỌC CƠ BẢN */
        body { background-color: #fff6eb; }
        
        .add-product-page {
            max-width: 800px; /* Giới hạn chiều rộng cho form cột dọc */
            margin: 20px auto;
            background: #fff;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 0 10px rgba(0,0,0,0.08);
        }

        .add-product-page h2 {
            text-align: center;
            color: #2a7b3f;
            margin: 0 0 25px 0;
            font-size: 22px;
            font-weight: 600;
        }

        /* Nhãn và Nhóm Form */
        .form-group {
            margin-bottom: 20px;
        }
        
        .add-product-form label {
            display: block;
            margin-bottom: 8px;
            font-weight: 600;
            color: #333;
            font-size: 15px;
        }

        /* Input, Select, Textarea */
        .add-product-form input[type="text"],
        .add-product-form input[type="number"],
        .add-product-form select,
        .add-product-form textarea,
        /* Đặt FileUpload là block và chiếm chiều rộng */
        .add-product-form input[type="file"] {
            width: 100%; /* Chiếm toàn bộ chiều rộng có sẵn */
            padding: 10px 12px;
            box-sizing: border-box;
            border: 1px solid #ccc;
            border-radius: 6px;
            font-size: 15px;
            transition: border-color 0.2s ease;
            display: block; 
        }

        .add-product-form textarea {
            resize: vertical;
            min-height: 100px; /* Cao hơn một chút so với mô tả ban đầu */
        }

        /* Focus */
        .add-product-form input:focus,
        .add-product-form select:focus,
        .add-product-form textarea:focus {
            border-color: #2a7b3f;
            outline: none;
        }

        /* Nút */
        .form-buttons {
            margin-top: 25px;
            text-align: center;
        }

        .btn-save, .btn-cancel {
            padding: 10px 25px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            font-size: 15px;
            font-weight: 600;
        }

        .btn-save {
            background: #007b2e;
            color: white;
            margin-right: 10px;
        }

        .btn-cancel {
            background: #ccc;
            color: #333;
        }
        
        .btn-save:hover { background: #028d35; }
        .btn-cancel:hover { background: #aaa; }
        
        .error-msg {
            color: #e74c3c;
            font-weight: 600;
            margin-bottom: 15px;
            display: block;
            text-align: center;
        }
    </style>

    <div class="breadcrumb">
        <a href="TrangChu.aspx"><i class="fa fa-home"></i> Trang chủ</a> › 
        <a href="QLHeThong.aspx">Quản lý hệ thống</a> › 
        <span>Thêm Sản Phẩm</span>
    </div>
    
    <div class="add-product-page">
        <h2>THÊM SẢN PHẨM MỚI</h2>

        <asp:Panel ID="pnlAddProduct" runat="server" CssClass="add-product-form">
                        
            <asp:Label ID="lblMessage" runat="server" CssClass="error-msg" Visible="false"></asp:Label>

            <label>Tên sản phẩm:</label>
        <asp:TextBox ID="txtTenSP" runat="server"></asp:TextBox>

            <label>Tác giả:</label>
           <asp:TextBox ID="txtTacGia" runat="server"></asp:TextBox>

            <label>Nhà xuất bản:</label>
          <asp:TextBox ID="txtNXB" runat="server"></asp:TextBox>

            <label>Giá bán (VNĐ):</label>
            <asp:TextBox ID="txtGia" runat="server" TextMode="Number"></asp:TextBox>

            <label>Danh mục:</label>
            <asp:DropDownList ID="ddlDanhMuc" runat="server">
                <asp:ListItem Value="" Selected="True">-- Chọn danh mục --</asp:ListItem>
                <asp:ListItem>Sách Văn Học</asp:ListItem>
                <asp:ListItem>Sách Kinh Tế</asp:ListItem>
                <asp:ListItem>Sách Thiếu Nhi</asp:ListItem>
                <asp:ListItem>Kỹ Năng Sống</asp:ListItem>
                <asp:ListItem>Sách Ngoại Ngữ</asp:ListItem>
                <asp:ListItem>Tiểu Thuyết</asp:ListItem>
                <asp:ListItem>Giáo Khoa - Giáo Trình</asp:ListItem>
                <asp:ListItem>Tâm Lý - Hôn Nhân</asp:ListItem>
                <asp:ListItem>Sách Khuyến Mãi</asp:ListItem>
            </asp:DropDownList>

            <label>Hình ảnh sản phẩm:</label>
            <asp:FileUpload ID="fuAnh" runat="server" accept="image/*" />

            <label>Mô tả sản phẩm:</label>
            <asp:TextBox ID="txtMoTa" runat="server" TextMode="MultiLine" Rows="5" 
                placeholder="Nhập nội dung giới thiệu sách..."></asp:TextBox>
            
            <asp:TextBox ID="txtSoLuong" runat="server" Visible="false" Text="50" />
            <asp:TextBox ID="txtNgayThem" runat="server" Visible="false" TextMode="Date" />
            <asp:DropDownList ID="ddlTrangThai" runat="server" Visible="false">
                <asp:ListItem Value="Đang bán" Selected="True" />
            </asp:DropDownList>
            <asp:TextBox ID="txtMoTaNgan" runat="server" Visible="false" Text="Mô tả ngắn mặc định." />
            <asp:TextBox ID="txtMoTaChiTiet" runat="server" Visible="false" Text="<p>Mô tả chi tiết mặc định.</p>" />
            
            <div class="form-buttons">
                <asp:Button ID="btnLuu" runat="server" Text="Lưu sản phẩm" CssClass="btn-save"
                    OnClick="btnLuu_Click" />
                <asp:Button ID="btnHuy" runat="server" Text="Hủy" CssClass="btn-cancel" 
                    CausesValidation="false" OnClick="btnHuy_Click" />
            </div>

        </asp:Panel>
    </div>
</asp:Content>
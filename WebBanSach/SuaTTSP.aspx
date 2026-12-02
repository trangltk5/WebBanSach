<%@ Page Title="Cập nhật sản phẩm" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SuaTTSP.aspx.cs" Inherits="WebBanSach.SuaTTSP" ValidateRequest="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style> 
        /* ==================================== */
/* 1. Thiết lập chung (SuaTTSP.aspx) */
/* ==================================== */

.edit-product-page {
    /* Đảm bảo form nằm giữa và có giới hạn chiều rộng */
    max-width: 800px;
    margin: 20px auto;
    background-color: white;
    padding: 30px;
    border-radius: 8px;
    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
}

    .edit-product-page h2 {
        color: #28a745; /* Màu xanh lá cây cho tiêu đề */
        margin-bottom: 25px;
        text-align: center;
        font-weight: 600;
    }

/* ==================================== */
/* 2. Form Groups & Input Fields */
/* ==================================== */

.form-group {
    margin-bottom: 15px;
    display: flex;
    align-items: center; /* Căn chỉnh nhãn và ô input */
}

    .form-group label {
        /* Thiết lập chiều rộng cố định cho nhãn */
        width: 150px;
        font-weight: bold;
        display: block;
        padding-right: 10px;
    }

.input {
    flex-grow: 1; /* Cho phép input mở rộng tối đa */
    padding: 10px;
    border: 1px solid #ccc;
    border-radius: 4px;
    font-size: 1em;
    /* Giới hạn chiều rộng để không bị quá dài */
    max-width: calc(100% - 160px);
    box-sizing: border-box; /* Tính padding và border vào chiều rộng */
}

    /* Định dạng đặc biệt cho các trường chỉ đọc */
    .input[readonly] {
        background-color: #e9ecef; /* Màu xám nhạt */
        cursor: not-allowed;
        color: #555;
    }

/* ==================================== */
/* 3. Image Preview và File Upload */
/* ==================================== */

.image-preview {
    margin-top: 20px;
    text-align: left;
    padding: 15px;
    border: 1px dashed #ccc;
    border-radius: 4px;
    margin-bottom: 20px;
}

    .image-preview label {
        font-weight: bold;
        display: block;
        margin-bottom: 10px;
    }

    .image-preview img {
        border: 1px solid #ddd;
        padding: 5px;
        border-radius: 4px;
        display: block; /* Đảm bảo hình ảnh chiếm 1 dòng riêng */
        margin-top: 10px;
    }

/* ==================================== */
/* 4. Nút bấm & Thông báo */
/* ==================================== */

.form-buttons {
    text-align: center;
    margin-top: 30px;
    border-top: 1px solid #eee;
    padding-top: 20px;
}

.btn-save, .btn-cancel {
    padding: 10px 20px;
    border: none;
    border-radius: 4px;
    cursor: pointer;
    font-weight: bold;
    margin: 0 10px;
    text-decoration: none; /* Áp dụng cho ASP:Button */
    min-width: 120px;
}

.btn-save {
    background-color: #28a745; /* Xanh lá */
    color: white;
}

    .btn-save:hover {
        background-color: #218838;
    }

.btn-cancel {
    background-color: #6c757d; /* Xám */
    color: white;
}

    .btn-cancel:hover {
        background-color: #5a6268;
    }

        .error-message {
            color: #dc3545;
            background-color: #f8d7da;
            border: 1px solid #f5c6cb;
            padding: 10px;
            border-radius: 4px;
            margin-bottom: 15px;
            text-align: center;
            font-weight: bold;
        }
    </style>
    <div class="breadcrumb">
        <a href="TrangChu.aspx"><i class="fa fa-home"></i> Trang chủ</a> › 
        <a href="QLHeThong.aspx">Quản lý hệ thống</a> › 
        <a href="TrangDanhSachSP.aspx">Danh sách sản phẩm</a> › 
        <span>Sửa sản phẩm</span>
    </div>

    <section class="edit-product-page">
        <h2>🛠️ Cập nhật thông tin sản phẩm</h2>

        <asp:Label ID="lblThongBao" runat="server" CssClass="error-message" Visible="false"></asp:Label>

        <div class="form-group">
            <label>Mã sản phẩm:</label>
            <asp:TextBox ID="txtMaSP" runat="server" CssClass="input" ReadOnly="true"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Tên sách:</label>
            <asp:TextBox ID="txtTenSP" runat="server" CssClass="input"></asp:TextBox>
        </div>
        
        <div class="form-group">
            <label>Giá cũ (VNĐ):</label>
            <asp:TextBox ID="txtGiaCu" runat="server" CssClass="input" TextMode="Number"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Giá mới (VNĐ):</label>
            <asp:TextBox ID="txtGiaMoi" runat="server" CssClass="input" TextMode="Number"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Tác giả:</label>
            <asp:TextBox ID="txtTacGia" runat="server" CssClass="input"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Nhà xuất bản:</label>
            <asp:TextBox ID="txtNXB" runat="server" CssClass="input"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Danh mục:</label>
            <asp:TextBox ID="txtDanhMuc" runat="server" CssClass="input"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Số lượng:</label>
            <asp:TextBox ID="txtSoLuong" runat="server" CssClass="input" TextMode="Number"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Ngày thêm:</label>
            <asp:TextBox ID="txtNgayThem" runat="server" CssClass="input" TextMode="Date"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>Trạng thái:</label>
            <asp:DropDownList ID="ddlTrangThai" runat="server" CssClass="input">
                <asp:ListItem Text="Đang bán" Value="Đang bán" />
                <asp:ListItem Text="Ngừng bán" Value="Ngừng bán" />
            </asp:DropDownList>
        </div>
        
                <div class="form-group">
            <label>Chọn ảnh mới (từ máy):</label><br />
            <asp:FileUpload ID="fuAnh" runat="server" CssClass="input" />
        </div>

        <div class="image-preview">
            <asp:Label>Ảnh hiện tại:</asp:Label><br/>
            <asp:Image ID="imgPreview" runat="server" Width="150px" Height="200px" />
        </div>
        
        <div class="form-group" style="display:none;">
            <asp:TextBox ID="txtMoTaNgan" runat="server" TextMode="MultiLine" />
            <asp:TextBox ID="txtMoTaChiTiet" runat="server" TextMode="MultiLine" />
            <asp:TextBox ID="txtAnhPhu" runat="server" />
        </div>


        <div class="form-buttons">
            <asp:Button ID="btnLuu" runat="server" Text="💾 Lưu thay đổi" CssClass="btn-save" OnClick="btnLuu_Click" />
            <asp:Button ID="btnHuy" runat="server" Text="↩ Quay lại" CssClass="btn-cancel" PostBackUrl="~/TrangDanhSachSP.aspx" />
        </div>
    </section>
</asp:Content>
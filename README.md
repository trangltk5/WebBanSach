# 📚 WebBanSach - Website Thương Mại Điện Tử Bán Sách

> Website thương mại điện tử bán sách được xây dựng bằng **C# / ASP.NET WebForms (.NET Framework 4.7.2)**, hỗ trợ đầy đủ luồng mua sắm cho khách hàng và quản trị hệ thống cho Admin.

## ✨ Tính năng chính

### Dành cho Khách hàng (User)
- **Trang chủ & Danh mục sách:** Hiển thị sách nổi bật, danh sách sản phẩm (`TrangChu.aspx`, `TrangDanhSachSP.aspx`).
- **Chi tiết sản phẩm & Tìm kiếm:** Xem thông tin chi tiết (tác giả, NXB, giá cũ/mới, mô tả, ảnh phụ) và tìm kiếm sách (`TrangChiTiet.aspx`, `TrangTimKiem.aspx`).
- **Giỏ hàng & Thanh toán:** Thêm/cập nhật giỏ hàng (`GioHang.aspx`), đặt hàng và xác nhận thanh toán (`ThanhToan.aspx`, `HoanTatThanhToan.aspx`).
- **Tài khoản:** Đăng ký và đăng nhập (`TrangDangKy.aspx`, `TrangDangNhap.aspx`).

### Dành cho Quản trị viên (Admin)
- **Quản lý sản phẩm:** Thêm sách mới (`TrangThemSanPham.aspx`), chỉnh sửa thông tin sách (`SuaTTSP.aspx`).
- **Quản lý đơn hàng & Người dùng:** Theo dõi đơn hàng (`TrangQuanLyDonHang.aspx`), danh sách người dùng (`TrangDanhSachNguoiDK.aspx`) và quản trị hệ thống (`QLHeThong.aspx`).

## 🛠 Công nghệ sử dụng

- **Ngôn ngữ & Framework:** C#, ASP.NET WebForms (.NET Framework 4.7.2)
- **Giao diện:** HTML, CSS (`Style.css`), Master Page (`Site1.Master`)
- **Quản lý dữ liệu:** `HttpApplication` / Session State (`Global.asax.cs`, `SanPham.cs`, `User.cs`)

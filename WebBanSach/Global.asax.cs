using System;
using System.Collections.Generic;
using System.Web;

namespace WebBanSach
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Định nghĩa dữ liệu không mặc định
            const int SO_LUONG_KHO_MAC_DINH = 20;
            const string NGAY_THEM_MAC_DINH = "10/11/2025";
            const string TRANG_THAI_MAC_DINH = "Đang bán";

            // ===== DANH SÁCH NGƯỜI DÙNG =====
            List<User> userList = new List<User>
            {
                  new User("admin", "123", "admin", "0987654321"),

                new User("user", "123", "user", "0123456789")
            };
            Application["UserList"] = userList;

            string moTaChung = @"
<p><strong>Kích thước:</strong> 14 x 20.5 cm</p>
<p><strong>Số trang:</strong> 320</p>
<p><strong>Loại bìa:</strong> Bìa mềm</p>
<p><strong>Nội dung:</strong> Mỗi cuốn sách là một hành trình cảm xúc, đem đến cho bạn những góc nhìn mới mẻ về cuộc sống, tình yêu và bản thân.</p>
<p><strong>Thông điệp:</strong> Đọc sách là cách tốt nhất để sống chậm lại, suy ngẫm và hiểu mình hơn giữa guồng quay cuộc sống hiện đại.</p>";

            // ===== DANH SÁCH SẢN PHẨM (SÁCH) - SỬ DỤNG HÀM TẠO 14 THAM SỐ VÀ DANH MỤC MỚI =====
            List<SanPham> sanPhamList = new List<SanPham>
            {
                // =========================================================================================================
                // SÁCH NỔI BẬT (Phân loại lại)
                // =========================================================================================================

                // ID: 1 - Báu vật mang tên tôi -> Kỹ Năng Sống/Tâm Lý
                new SanPham(1, "Báu vật mang tên tôi", 0.0, 99000.0,
                    "Một câu chuyện nhẹ nhàng và sâu sắc.", "Image/noibat1.jpg",
                    new List<string> { "Image/anh1_1.jpg" },
                    "<p>Giới thiệu về hành trình tìm lại chính mình.</p>",
                    "Kim Do Seul", "NXB Lao Động", "Tâm Lý - Hôn Nhân", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 2 - Từng gắn bó, từng yêu thương -> Sách Văn Học
                new SanPham(2, "Từng gắn bó, từng yêu thương", 0.0, 107000.0,
                    "Câu chuyện tình yêu đầy cảm xúc.", "Image/noibat2.jpg",
                    new List<string> { "Image/anh2_1.jpg" },
                    "<p>Tựa như một bức thư tình dịu dàng.</p>",
                    "Trang Quý Thanh", "NXB Văn Học", "Sách Văn Học", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 3 - Đi Làm Hạnh Phúc -> Kỹ Năng Sống
                new SanPham(3, "Đi Làm Hạnh Phúc", 0.0, 111000.0,
                    "Bí quyết để tìm thấy niềm vui trong công việc.", "Image/noibat3.jpg",
                    new List<string> { "Image/anh3_1.jpg" },
                    "<p>Cuốn sách dành cho người trẻ đang tìm kiếm ý nghĩa công việc.</p>",
                    "Trịnh Xuân Kiên", "NXB Phụ Nữ", "Kỹ Năng Sống", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 4 - Bước chuyển bản thể -> Kỹ Năng Sống
                new SanPham(4, "Bước chuyển bản thể", 0.0, 136000.0,
                    "Khám phá tiềm năng bên trong bạn.", "Image/noibat4.jpg",
                    new List<string> { "Image/anh4_1.jpg" },
                    "<p>A Shift in Being: Sự thay đổi từ bên trong.</p>",
                    "Leon Vanderpol", "NXB Lao Động", "Kỹ Năng Sống", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 5 - Tựa Thinh Không -> Tiểu Thuyết
                new SanPham(5, "Tựa Thinh Không", 0.0, 154000.0,
                    "Một câu chuyện cảm động về tình yêu và mất mát.", "Image/noibat5.jpg",
                    new List<string> { "Image/anh5_1.jpg" },
                    "<p>Tựa gốc: Like a Sky, Adamo Ada D'Adamo.</p>",
                    "Ada D’Adamo", "NXB Hội Nhà Văn", "Tiểu Thuyết", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),

                // ID: 6 - Nguyên Tắc Giao Dịch Trong Ngày -> Sách Kinh Tế
                new SanPham(6, "Nguyên Tắc Giao Dịch Trong Ngày", 0.0, 175500.0,
                    "Quy tắc vàng cho nhà giao dịch lướt sóng.", "Image/noibat6.jpg",
                    new List<string> { "Image/giao_dich_1.jpg" },
                    "<p>Day Trading 101, David Borman.</p>",
                    "David Borman", "NXB Kinh Tế", "Sách Kinh Tế", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 7 - Người Phụ Nữ Toàn Vẹn -> Kỹ Năng Sống
                new SanPham(7, "Người Phụ Nữ Toàn Vẹn", 0.0, 112500.0,
                    "Cẩm nang để sống trọn vẹn và tự tin.", "Image/noibat7.jpg",
                    new List<string> { "Image/phu_nu_1.jpg" },
                    "<p>Chị Mai Khôi chia sẻ về sự tự do cá nhân.</p>",
                    "Chị Mai Khôi", "NXB Phụ Nữ", "Kỹ Năng Sống", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 8 - Hồi Đó Chúng Ta Là Những Kẻ Ngốc -> Tiểu Thuyết
                new SanPham(8, "Hồi Đó Chúng Ta Là Những Kẻ Ngốc", 0.0, 197000.0,
                    "Tiểu thuyết nhẹ nhàng về tuổi trẻ.", "Image/noibat8.jpg",
                    new List<string> { "Image/ke_ngoc_1.jpg" },
                    "<p>Tác phẩm nổi tiếng của Higashino Keigo.</p>",
                    "Higashino Keigo", "NXB Văn Học", "Tiểu Thuyết", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 9 - Năng Lượng Bản Thể -> Tâm Lý - Hôn Nhân
                new SanPham(9, "Năng Lượng Bản Thể", 0.0, 161000.0,
                    "Tâm lý học và thiền định cho cuộc sống bình an.", "Image/noibat9.jpg",
                    new List<string> { "Image/nang_luong_1.jpg" },
                    "<p>Sách của Amber Leon.</p>",
                    "Amber Leon", "NXB Trẻ", "Tâm Lý - Hôn Nhân", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 10 - Chầm Chậm Trưởng Thành Thong Dong Rực Rỡ -> Kỹ Năng Sống
                new SanPham(10, "Chầm Chậm Trưởng Thành Thong Dong Rực Rỡ", 0.0, 98000.0,
                    "Lời khuyên về cách sống chậm và tận hưởng.", "Image/noibat10.jpg",
                    new List<string> { "Image/truong_thanh_1.jpg" },
                    "<p>Tập tản văn chữa lành.</p>",
                    "Nguyễn Việt", "NXB Thanh Niên", "Kỹ Năng Sống", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),

                // =========================================================================================================
                // SÁCH KHUYẾN MÃI (Giữ nguyên DanhMuc = Sách Khuyến Mãi, Phân loại lại phụ)
                // =========================================================================================================

                // ID: 11 - Để Con Chăm Sóc Mẹ (-20%) -> Sách Văn Học/Khuyến Mãi
                new SanPham(11, "Để Con Chăm Sóc Mẹ", 150000.0, 120000.0,
                    "Câu chuyện cảm động về tình mẹ con.", "Image/km1.jpg",
                    new List<string> { "Image/km1_1.jpg" },
                    "<p>Tác giả Miep.</p>",
                    "MIEW", "NXB Phụ Nữ", "Sách Khuyến Mãi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 12 - Bóng Đêm Bát Xích Môn-Án Mạng Cảng Cá (-10%) -> Tiểu Thuyết/Khuyến Mãi
                new SanPham(12, "Bóng Đêm Bát Xích Môn-Án Mạng Cảng Cá", 230000.0, 207000.0,
                    "Tiểu thuyết trinh thám ly kỳ.", "Image/km2.jpg",
                    new List<string> { "Image/km2_1.jpg" },
                    "<p>Tác giả Trương Phục Kiến.</p>",
                    "Trương Phục Kiến", "NXB Văn Học", "Sách Khuyến Mãi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 13 - Những Giấc Mơ Ở Hiệu Sách Morisaki 2 (-10%) -> Tiểu Thuyết/Khuyến Mãi
                new SanPham(13, "Những Giấc Mơ Ở Hiệu Sách Morisaki 2", 115000.0, 103500.0,
                    "Tiểu thuyết chữa lành, phần 2.", "Image/km3.jpg",
                    new List<string> { "Image/km3_1.jpg" },
                    "<p>Tác giả Satoshi Yagisawa.</p>",
                    "Satoshi Yagisawa", "NXB Hội Nhà Văn", "Sách Khuyến Mãi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 14 - Bốn Mùa Thương Em (-10%) -> Sách Văn Học/Khuyến Mãi
                new SanPham(14, "Bốn Mùa Thương Em", 89000.0, 80100.0,
                    "Tản văn nhẹ nhàng về tình yêu.", "Image/km4.jpg",
                    new List<string> { "Image/km4_1.jpg" },
                    "<p>Tác giả Trà & Thỏ.</p>",
                    "Trà & Thỏ", "NXB Phụ Nữ", "Sách Khuyến Mãi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 15 - Để Tâm Trí Là Nơi An Trú (-10%) -> Kỹ Năng Sống/Khuyến Mãi
                new SanPham(15, "Để Tâm Trí Là Nơi An Trú", 139000.0, 125100.0,
                    "Sách về thiền định và chánh niệm.", "Image/km5.jpg",
                    new List<string> { "Image/km5_1.jpg" },
                    "<p>Marianne R. M. Scibelli.</p>",
                    "Marianne R. M. Scibelli", "NXB Lao Động", "Sách Khuyến Mãi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 16 - Một Chút Đáng Yêu Nhiều Chút Ngọt Ngào (-10%) -> Sách Văn Học/Khuyến Mãi
                new SanPham(16, "Một Chút Đáng Yêu Nhiều Chút Ngọt Ngào", 219000.0, 197100.0,
                    "Sách về tình yêu lãng mạn.", "Image/km6.jpg",
                    new List<string> { "Image/km6_1.jpg" },
                    "<p>Bìa sách hình bánh kem.</p>",
                    "Tác giả ẩn danh", "NXB Thanh Niên", "Sách Khuyến Mãi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 17 - Mật Ngữ Tinh Thể (-10%) -> Tâm Lý - Hôn Nhân/Khuyến Mãi
                new SanPham(17, "Mật Ngữ Tinh Thể", 195000.0, 175500.0,
                    "Khám phá ý nghĩa của đá và tinh thể.", "Image/km7.jpg",
                    new List<string> { "Image/km7_1.jpg" },
                    "<p>Tác giả Judy Hall.</p>",
                    "Judy Hall", "NXB Tổng Hợp TPHCM", "Sách Khuyến Mãi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 18 - Tâm Trí Tự Chữa Lành (-10%) -> Tâm Lý - Hôn Nhân/Khuyến Mãi
                new SanPham(18, "Tâm Trí Tự Chữa Lành", 195000.0, 175500.0,
                    "Kỹ thuật trị liệu tâm lý.", "Image/km8.jpg",
                    new List<string> { "Image/km8_1.jpg" },
                    "<p>Dr. Allan E. Wylie.</p>",
                    "Dr. Allan E. Wylie", "NXB Dân Trí", "Sách Khuyến Mãi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 19 - Không Mưu Cầu Hạnh Phúc (-10%) -> Kỹ Năng Sống/Khuyến Mãi
                new SanPham(19, "Không Mưu Cầu Hạnh Phúc - Một Hướng Dẫn Cho Thực Hành Pháp Sơ Khởi", 149000.0, 134100.0,
                    "Sách về Phật giáo và hạnh phúc.", "Image/km9.jpg",
                    new List<string> { "Image/km9_1.jpg" },
                    "<p>Hướng dẫn thực hành pháp sơ khởi.</p>",
                    "Bhante Henepola Gunaratana", "NXB Hồng Đức", "Sách Khuyến Mãi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 20 - Ngủ Ít Vẫn Khỏe - 5 Tiếng Là Đủ Sao Phải Là 8? (-10%) -> Kỹ Năng Sống/Khuyến Mãi
                new SanPham(20, "Ngủ Ít Vẫn Khỏe - 5 Tiếng Là Đủ Sao Phải Là 8?", 159000.0, 116100.0,
                    "Khoa học về giấc ngủ.", "Image/km10.jpg",
                    new List<string> { "Image/km10_1.jpg" },
                    "<p>Tác giả Satō Toshihiko.</p>",
                    "Satō Toshihiko", "NXB Thanh Niên", "Sách Khuyến Mãi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),

                // =========================================================================================================
                // SÁCH THIẾU NHI (Giữ nguyên DanhMuc = Sách Thiếu Nhi)
                // =========================================================================================================

                // ID: 21 - Combo Sách Con Có Thể Tự Bảo Vệ Mình
                new SanPham(21, "Combo Sách Con Có Thể Tự Bảo Vệ Mình", 0.0, 202000.0,
                    "Bộ sách kỹ năng sống cho trẻ.", "Image/thieunhi1.jpg",
                    new List<string> { "Image/tn1_1.jpg" },
                    "<p>Giúp bé tự tin và an toàn.</p>",
                    "Tác giả nhiều người", "NXB Giáo Dục", "Sách Thiếu Nhi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 22 - Con Không Bao Giờ Đi Cùng Người Lạ
                new SanPham(22, "Con Không Bao Giờ Đi Cùng Người Lạ", 0.0, 76000.0,
                    "Truyện tranh dạy bé về an toàn.", "Image/thieunhi2.jpg",
                    new List<string> { "Image/tn2_1.jpg" },
                    "<p>Giúp bé nhận biết người lạ.</p>",
                    "Dagmar Geisler", "NXB Lao Động", "Sách Thiếu Nhi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 23 - 10 Vạn Câu Hỏi Vì Sao? - Văn Hóa - Xã Hội - Kinh Nghiệm
                new SanPham(23, "10 Vạn Câu Hỏi Vì Sao? - Văn Hóa - Xã Hội - Kinh Nghiệm", 0.0, 45000.0,
                    "Sách kiến thức bách khoa cho trẻ.", "Image/thieunhi3.jpg",
                    new List<string> { "Image/tn3_1.jpg" },
                    "<p>Giải đáp mọi thắc mắc của bé.</p>",
                    "Tác giả nhiều người", "NXB Thanh Niên", "Sách Thiếu Nhi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 24 - Sổ Tô Màu Chibi - Lạc Vào Thế Giới Cổ Tích
                new SanPham(24, "Sổ Tô Màu Chibi - Lạc Vào Thế Giới Cổ Tích", 0.0, 79000.0,
                    "Sách tô màu giải trí.", "Image/thieunhi4.jpg",
                    new List<string> { "Image/tn4_1.jpg" },
                    "<p>Tô màu hình ảnh cổ tích dễ thương.</p>",
                    "Tác giả ẩn danh", "NXB Mỹ Thuật", "Sách Thiếu Nhi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 25 - Vừa Tô Màu Vừa Kể Chuyện - Hạt Mầm Vui Hội Bốn Mùa
                new SanPham(25, "Vừa Tô Màu Vừa Kể Chuyện - Hạt Mầm Vui Hội Bốn Mùa", 0.0, 65000.0,
                    "Kết hợp tô màu và kể chuyện.", "Image/thieunhi5.jpg",
                    new List<string> { "Image/tn5_1.jpg" },
                    "<p>Hạt Mầm vui nhộn qua bốn mùa.</p>",
                    "Tác giả ẩn danh", "NXB Phụ Nữ", "Sách Thiếu Nhi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 26 - Bé Bị Hiểu Lầm , Phải Làm Sao Đây ?
                new SanPham(26, "Bé Bị Hiểu Lầm , Phải Làm Sao Đây ? - Truyện Tranh Bồi Dưỡng Tâm Lý Lành Mạnh Cho Trẻ", 0.0, 31000.0,
                    "Truyện tranh tâm lý cho trẻ.", "Image/thieunhi6.jpg",
                    new List<string> { "Image/tn6_1.jpg" },
                    "<p>Giúp bé giải quyết vấn đề hiểu lầm.</p>",
                    "Tác giả ẩn danh", "NXB Dân Trí", "Sách Thiếu Nhi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 27 - Kĩ Năng Nhận Thức, Quản Lý Bản Thân: Tớ Tin Vào Bản Thân
                new SanPham(27, "Kĩ Năng Nhận Thức, Quản Lý Bản Thân: Tớ Tin Vào Bản Thân", 0.0, 45000.0,
                    "Sách phát triển kỹ năng cho trẻ.", "Image/thieunhi7.jpg",
                    new List<string> { "Image/tn7_1.jpg" },
                    "<p>Giúp bé xây dựng niềm tin.</p>",
                    "BELIEVE IN YOURSELF", "NXB Giáo Dục", "Sách Thiếu Nhi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 28 - Sách Tương Tác - Cùng Học Cùng Chơi Với Peppa Pig
                new SanPham(28, "Sách Tương Tác - Cùng Học Cùng Chơi Với Peppa Pig - Ngày Lễ Tình Nhân Ngọt Ngào", 0.0, 62000.0,
                    "Sách tương tác Peppa Pig.", "Image/thieunhi8.jpg",
                    new List<string> { "Image/tn8_1.jpg" },
                    "<p>Học cùng Peppa Pig trong dịp Lễ Tình Nhân.</p>",
                    "Tác giả ẩn danh", "NXB Lao Động", "Sách Thiếu Nhi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH),
                    
                // ID: 29 - Triết Học Quả Trứng Và Những Đáp Án Khủng Long
               new SanPham(29, "Triết Học Quả Trứng Và Những Đáp Án Khủng Long", 0.0, 152000.0,
                                "Truyện tranh về tư duy và khủng long.", // moTaNgan
                                "Image/thieunhi9.jpg", // hinhAnh
                                new List<string> { "Image/tn9_1.jpg" }, // ✅ AnhPhu (Tham số thứ 7)
                                "<p>Matt Whyman.</p>", // ✅ MoTaChiTiet (Tham số thứ 8)
                                "Matt Whyman", // tacGia (Tham số thứ 9)
                                "NXB Trẻ", // nxb (Tham số thứ 10)
                                "Sách Thiếu Nhi", // danhMuc
                                SO_LUONG_KHO_MAC_DINH, // soLuong
                                NGAY_THEM_MAC_DINH, // ngayThem
                                TRANG_THAI_MAC_DINH), // trangThai
                    
                // ID: 30 - Cùng Nhập Vai : Bác Sỹ Thú Y
                new SanPham(30, "Cùng Nhập Vai : Bác Sỹ Thú Y", 0.0, 189000.0,
                    "Sách đồ chơi nhập vai.", "Image/thieunhi10.jpg",
                    new List<string> { "Image/tn10_1.jpg" },
                    "<p>Giúp bé khám phá nghề Bác sĩ Thú Y.</p>",
                    "Tác giả ẩn danh", "NXB Mỹ Thuật", "Sách Thiếu Nhi", SO_LUONG_KHO_MAC_DINH, NGAY_THEM_MAC_DINH, TRANG_THAI_MAC_DINH)
            };

            // Gán thông tin chung và chi tiết (Tác giả/NXB) vào MoTaChiTiet cho tất cả sản phẩm
            foreach (var sp in sanPhamList)
            {
                sp.MoTaChiTiet = $@"
<p><strong>Tác giả:</strong> {sp.TacGia}</p>
<p><strong>NXB:</strong> {sp.NXB}</p>
<p><strong>Nhà cung cấp:</strong> AZ Books</p>
{moTaChung}
{sp.MoTaChiTiet}";
            }

            // ===== LƯU DỮ LIỆU TOÀN CỤC =====
            Application["SanPhamList"] = sanPhamList;
        }
    }
}
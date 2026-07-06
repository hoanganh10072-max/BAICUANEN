# LUỒNG NGƯỜI DÙNG - WEBSITE VLXD CỬA NÊN

Tài liệu mô tả luồng hoạt động (user flow) của từng chức năng chính trong hệ thống.

---

## PHẦN I - LUỒNG KHÁCH HÀNG (User Area)

### 1. Luồng xem trang chủ

**Điểm vào:** `http://localhost/` hoặc `/User/Home/Index`

```
[Người dùng] → Mở website
     ↓
[Trang chủ]
  • Hiển thị banner
  • Danh mục sản phẩm (6 loại)
  • Sản phẩm nổi bật (8 SP)
  • Các tiện ích (giao hàng, hỗ trợ...)
     ↓
[Chọn hành động]
  ├── Click danh mục → Xem SP theo loại
  ├── Click sản phẩm → Xem chi tiết SP
  ├── Click "Thêm vào giỏ" → Thêm SP vào giỏ
  └── Click menu → Trang khác (Giới thiệu, Liên hệ...)
```

---

### 2. Luồng đăng ký tài khoản

**Điểm vào:** `/User/Account/Register`

```
[Khách vãng lai] → Click "Đăng ký" trên top bar
     ↓
[Form đăng ký]
  Nhập: TenDangNhap, MatKhau, XacNhanMK, HoTen, Email, SDT, DiaChi
     ↓
[Submit form]
     ↓
[Server validate]
  ├── Thiếu trường bắt buộc? → Báo lỗi, quay lại form
  ├── MK và XacNhanMK không khớp? → Báo lỗi
  ├── TenDangNhap đã tồn tại? → Báo lỗi
  └── OK → Insert vào bảng KhachHang
     ↓
[Redirect → Login]
  Hiển thị "Đăng ký thành công! Vui lòng đăng nhập"
```

---

### 3. Luồng đăng nhập

**Điểm vào:** `/User/Account/Login`

```
[Khách vãng lai] → Click "Đăng nhập"
     ↓
[Form đăng nhập]
  Nhập: TenDangNhap, MatKhau
     ↓
[Submit]
     ↓
[KhachHang.Login()]
  ├── Sai thông tin → Báo lỗi, quay lại form
  └── Đúng → Lưu vào Session["KhachHang"]
     ↓
[Redirect → Trang chủ]
  Top bar hiển thị: "Xin chào, {HoTen}"
```

---

### 4. Luồng xem sản phẩm theo danh mục

**Điểm vào:** `/User/Product/Index?loai=1`

```
[Người dùng] → Click danh mục ở menu/trang chủ
     ↓
[GET /User/Product/Index?loai={id}]
     ↓
[Load dữ liệu]
  • SanPham.GetByLoai(id)
  • LoaiSP.GetAll() (cho sidebar)
     ↓
[Hiển thị danh sách SP]
  Sidebar bên trái: tất cả danh mục (highlight loại đang xem)
  Grid: các SP thuộc loại đó
     ↓
[Chọn tiếp]
  ├── Click SP khác → Chi tiết
  ├── Click "Thêm vào giỏ" → Thêm nhanh
  └── Click danh mục khác → Đổi loại
```

---

### 5. Luồng xem chi tiết sản phẩm

**Điểm vào:** `/User/Product/Details/{id}`

```
[Người dùng] → Click SP
     ↓
[GET /User/Product/Details/{id}]
     ↓
[SanPham.GetById(id)]
  ├── Không tồn tại → 404
  └── OK → Load thêm SanPham.GetByLoai() cho SP liên quan
     ↓
[Trang chi tiết]
  • Hình ảnh
  • Thông tin: tên, loại, giá, ĐVT, tồn kho, mô tả
  • Ô nhập số lượng
  • Nút "Thêm vào giỏ"
  • SP liên quan cùng loại
     ↓
[Người dùng]
  ├── Chọn số lượng → Nhấn "Thêm vào giỏ" → POST /Cart/Add
  └── Xem SP liên quan
```

---

### 6. Luồng tìm kiếm sản phẩm

**Điểm vào:** Ô tìm kiếm trên header

```
[Người dùng] → Nhập từ khóa, nhấn tìm
     ↓
[GET /User/Product/Search?keyword=xxx]
     ↓
[SanPham.Search(keyword)]
  Query: WHERE TenSP LIKE '%keyword%'
     ↓
[Trang kết quả]
  ├── Không tìm thấy → Thông báo "Không có kết quả"
  └── Có kết quả → Hiển thị grid SP
```

---

### 7. Luồng giỏ hàng

**Session-based cart** — key: `Session["GioHang"]`

```
[Trang SP] → Click "Thêm vào giỏ"
     ↓
[POST /User/Cart/Add?maSP=X&soLuong=Y]
  Hoặc GET /User/Cart/AddQuick/{id}
     ↓
[Cart.Them(sp, sl)]
  ├── SP đã có trong giỏ → Cộng dồn số lượng
  └── SP mới → Thêm mới
     ↓
[Redirect → /User/Cart/Index]
  Thông báo "Đã thêm X vào giỏ"
     ↓
[Trang giỏ hàng]
  Bảng: Sản phẩm | Đơn giá | Số lượng | Thành tiền | Xóa
     ↓
[Người dùng chọn hành động]
  ├── Đổi số lượng → POST /Cart/Update
  ├── Xóa 1 SP → GET /Cart/Remove/{id}
  ├── Xóa tất cả → GET /Cart/Clear
  ├── "Tiếp tục mua" → Về trang SP
  └── "Đặt hàng" → /Order/Checkout
```

---

### 8. Luồng đặt hàng (Checkout)

**Điểm vào:** `/User/Order/Checkout`

```
[Trang giỏ hàng] → Click "Đặt hàng"
     ↓
[GET /User/Order/Checkout]
     ↓
[Kiểm tra]
  ├── Chưa login? → Redirect /Account/Login
  ├── Giỏ trống? → Redirect /Cart/Index
  └── OK → Hiển thị form thanh toán
     ↓
[Form thanh toán]
  • Prefill từ hồ sơ KH (HoTen, SDT, DiaChi)
  • Người dùng có thể chỉnh sửa
  • Ghi chú (tùy chọn)
  • Tóm tắt đơn hàng bên phải
     ↓
[POST /User/Order/Checkout]
     ↓
[Server validate]
  ├── Thiếu HoTen/SDT/DiaChi? → Báo lỗi
  └── OK → BEGIN TRANSACTION
       • INSERT vào DonHang
       • INSERT các dòng ChiTietDonHang
       • UPDATE SanPham.SoLuong -= SL đặt
       • COMMIT
       • Cart.XoaTatCa() (dọn giỏ)
     ↓
[Redirect → /Order/Success/{maDH}]
  Trang cảm ơn, hiển thị mã đơn
```

---

### 9. Luồng xem đơn hàng của tôi

**Điểm vào:** `/User/Order/History`

```
[User đã login] → Click "Đơn hàng của tôi"
     ↓
[GET /User/Order/History]
  ├── Chưa login → Redirect Login
  └── OK → DonHang.GetByKhachHang(MaKH)
     ↓
[Danh sách đơn]
  Cột: Mã đơn | Ngày đặt | Tổng tiền | Trạng thái | Thao tác
     ↓
[Chọn thao tác]
  ├── Click "Chi tiết" → /Order/Detail/{id}
  └── Click "HĐ" → /Order/Invoice/{id} (mở tab mới)
     ↓
[Trang chi tiết đơn]
  • Thông tin người nhận
  • Danh sách SP đã đặt
  • Trạng thái đơn hàng
  • Nút "Xuất hóa đơn"
```

Trạng thái đơn: `Chờ xử lý → Đã xác nhận → Đang giao → Hoàn thành` (hoặc `Đã hủy`)

---

### 9b. Luồng xuất hóa đơn

**Điểm vào:** `/User/Order/Invoice/{id}` — có thể vào từ:
- Trang đặt hàng thành công (Success)
- Trang chi tiết đơn (Detail)
- Danh sách đơn (History)

```
[User đã login] → Click "🖨️ Xuất hóa đơn"
     ↓
[GET /User/Order/Invoice/{id}] (mở tab mới)
     ↓
[Kiểm tra]
  ├── Chưa login → Redirect Login
  ├── Đơn không tồn tại → 404
  ├── Đơn không thuộc user hiện tại → 404 (bảo mật)
  └── OK → Load DonHang + ChiTiet + KhachHang
     ↓
[Trang hóa đơn]
  Layout riêng (không navbar/footer), tối ưu cho in
  • Thông tin công ty (bên trên trái)
  • Số hóa đơn HD-000001, ngày, trạng thái (bên phải)
  • Thông tin khách hàng và địa chỉ giao
  • Bảng chi tiết SP: STT | Tên | ĐVT | SL | Đơn giá | Thành tiền
  • Tổng thanh toán
  • Ghi chú (nếu có)
  • Ô ký tên: Người mua | Người bán
     ↓
[Người dùng]
  ├── Click "🖨️ In hóa đơn" → mở hộp thoại print của trình duyệt
  │   → Có thể chọn "Save as PDF" để lưu file
  └── Click "← Quay lại đơn hàng" → về History
     ↓
[CSS @media print]
  Ẩn thanh nút, tối ưu màu nền cho khi in giấy
```

---

### 10. Luồng quản lý tài khoản

```
[User đã login]
     ↓
[Menu top bar] → "Tài khoản"
     ↓
[GET /User/Account/Profile]
     ↓
[Form thông tin]
  Sửa: HoTen, Email, SDT, DiaChi (không sửa được TenDangNhap)
     ↓
[POST /Account/Profile]
  KhachHang.Update() → Cập nhật Session
     ↓
[Reload trang]
  Thông báo "Cập nhật thông tin thành công"

--- Đổi mật khẩu ---
[Click "Đổi mật khẩu"] → /Account/ChangePassword
     ↓
[Form: MK cũ, MK mới, Xác nhận MK]
     ↓
[Validate]
  ├── MK cũ sai → Báo lỗi
  ├── XN MK ≠ MK mới → Báo lỗi
  └── OK → Update DB
```

---

### 11. Luồng đăng xuất

```
[User đã login] → Click "Đăng xuất"
     ↓
[GET /User/Account/Logout]
     ↓
[Session.Remove("KhachHang")]
     ↓
[Redirect → Trang chủ]
  Top bar hiển thị lại "Đăng nhập / Đăng ký"
```

---

## PHẦN II - LUỒNG QUẢN TRỊ (Admin Area)

### 1. Luồng đăng nhập Admin

**Điểm vào:** `/Admin` hoặc `/Admin/Account/Login`

```
[Truy cập /Admin]
     ↓
[Filter AdminBaseController]
  ├── Session["Admin"] == null → Redirect Login
  └── Đã login → Vào Dashboard
     ↓
[Form Login]
  Nhập: TenDangNhap, MatKhau
     ↓
[POST /Admin/Account/Login]
     ↓
[Admin.Login()]
  ├── Sai → Báo lỗi
  └── Đúng → Session["Admin"] = admin
     ↓
[Redirect → /Admin/Dashboard/Index]
```

Tài khoản mặc định: `admin / admin123`

---

### 2. Luồng Dashboard

**Điểm vào:** `/Admin/Dashboard/Index`

```
[Admin đã login] → Vào Dashboard
     ↓
[Load số liệu]
  • Đếm tổng SP, KH, đơn hàng
  • Đếm đơn "Chờ xử lý"
  • Tổng doanh thu (đơn "Hoàn thành")
  • Danh sách 10 đơn mới nhất
     ↓
[Hiển thị]
  • 5 thẻ thống kê
  • Bảng đơn hàng gần đây
     ↓
[Click "Xem"] → /Admin/Order/Detail/{id}
```

---

### 3. Luồng CRUD Loại sản phẩm

```
[Sidebar → "Loại sản phẩm"] → /Admin/Category/Index
     ↓
[Danh sách loại SP]
     ↓
┌── Thêm ──────────────────┐
│ Click "+ Thêm loại"      │
│ → /Category/Create       │
│ → Form: TenLoai, MoTa    │
│ → POST → Insert → Index  │
└──────────────────────────┘

┌── Sửa ───────────────────┐
│ Click "Sửa" tại 1 dòng   │
│ → /Category/Edit/{id}    │
│ → Form với data cũ       │
│ → POST → Update → Index  │
└──────────────────────────┘

┌── Xóa ───────────────────┐
│ Click "Xóa" → confirm    │
│ → /Category/Delete/{id}  │
│ ├── Có SP liên kết       │
│ │   → Báo "Không thể xóa"│
│ └── OK → Delete → Index  │
└──────────────────────────┘
```

---

### 4. Luồng CRUD Sản phẩm

```
[Sidebar → "Sản phẩm"] → /Admin/Product/Index
     ↓
[Bảng SP với hình thumb]
     ↓
┌── Thêm ──────────────────────────┐
│ /Product/Create                  │
│ Form:                            │
│   TenSP, MaLoai (dropdown),      │
│   DonGia, DonVi, SoLuong,        │
│   MoTa, HinhFile (upload),       │
│   NoiBat (checkbox)              │
│ POST + multipart/form-data       │
│ → Lưu file vào ~/Content/images/ │
│ → Insert vào DB                  │
└──────────────────────────────────┘

┌── Sửa ────────────────────────────┐
│ /Product/Edit/{id}                │
│ • Form với data cũ                │
│ • Hiển thị ảnh hiện tại           │
│ • Upload ảnh mới (tùy chọn)       │
│ POST → Update → Index             │
└───────────────────────────────────┘

┌── Xóa ────────────────────────────┐
│ /Product/Delete/{id}              │
│ ├── SP đã có trong đơn hàng       │
│ │   → Báo lỗi FK, không xóa được  │
│ └── OK → Delete                   │
└───────────────────────────────────┘
```

---

### 5. Luồng quản lý Đơn hàng

```
[Sidebar → "Đơn hàng"] → /Admin/Order/Index
     ↓
[Trang danh sách đơn hàng]
  • 5 thẻ thống kê: Tất cả, Chờ xử lý, Đang giao, Đã bán ra, Doanh thu
  • Tabs lọc trạng thái:
    [Tất cả] [Chờ xử lý] [Đã xác nhận] [Đang giao] [✅ Đã bán ra] [Đã hủy]
  • Bảng đơn: Mã | KH | Ngày | Tổng | Trạng thái | Thao tác
     ↓
[Chọn tab] → GET /Order/Index?trangThai=X
     ↓
[Chọn thao tác cho 1 đơn]
  ├── Click "Chi tiết" → /Order/Detail/{id}
  ├── Click "🖨️ HĐ" → /Order/Invoice/{id} (mở tab mới)
  └── Click "Xóa" → xác nhận → xóa

[Trang chi tiết đơn]
  • Thông tin KH và người nhận
  • Danh sách SP đặt
  • Trạng thái hiện tại
  • Form cập nhật trạng thái
  • Nút "🖨️ Xuất hóa đơn"
     ↓
[Đổi trạng thái]
  Chọn: Chờ xử lý / Đã xác nhận / Đang giao / Hoàn thành / Đã hủy
     ↓
[POST /Order/UpdateStatus]
  → UPDATE DonHang.TrangThai
  → Reload chi tiết
```

**Luồng trạng thái đơn:**
```
Chờ xử lý → Đã xác nhận → Đang giao → Hoàn thành (= "Đã bán ra")
     ↓
    Đã hủy (có thể hủy ở bất kỳ trạng thái nào trước Hoàn thành)
```

---

### 5b. Luồng xem đơn đã bán ra + xuất hóa đơn (Admin)

**Điểm vào:** `/Admin/Order/Index?trangThai=Hoàn thành` (nhấn tab "✅ Đã bán ra")

```
[Admin] → Sidebar "Đơn hàng" → tab "Đã bán ra"
     ↓
[Danh sách đơn Hoàn thành]
  Chỉ hiển thị các đơn đã bán, thẻ "Doanh thu" hiển thị tổng
     ↓
[Chọn 1 đơn để in hóa đơn]
  Click "🖨️ HĐ" ở cột thao tác
  Hoặc vào Chi tiết → "🖨️ Xuất hóa đơn"
     ↓
[GET /Admin/Order/Invoice/{id}] (mở tab mới)
     ↓
[Load DonHang + ChiTiet + KhachHang]
  Không giới hạn chủ đơn (admin thấy được tất cả)
     ↓
[Trang hóa đơn]
  Layout riêng, tối ưu in giấy
  • Header công ty + số HĐ HD-000001
  • Thông tin KH: HoTen, TenDangNhap, SDT, Email
  • Địa chỉ giao hàng
  • Bảng chi tiết SP: STT | Tên | ĐVT | SL | Đơn giá | Thành tiền
  • Tổng thanh toán
  • Ô ký tên Người mua / Người bán
     ↓
[Nút "🖨️ In hóa đơn"]
  → Mở dialog print → chọn máy in hoặc "Save as PDF"
```

**So sánh với luồng user:**
| | User | Admin |
|---|---|---|
| Đường dẫn | `/User/Order/Invoice/{id}` | `/Admin/Order/Invoice/{id}` |
| Quyền xem | Chỉ đơn của mình | Tất cả đơn |
| Vào từ | Success / Detail / History | Detail / Index (tab lọc) |

---

### 6. Luồng quản lý Khách hàng

```
[Sidebar → "Khách hàng"] → /Admin/Customer/Index
     ↓
[Bảng KH: Mã | TenDN | HoTen | Email | SDT | Ngày ĐK | Thao tác]
     ↓
┌── Xem chi tiết ─────────────┐
│ /Customer/Detail/{id}       │
│ • Thông tin KH              │
│ • Lịch sử đơn hàng của KH   │
└─────────────────────────────┘

┌── Xóa ──────────────────────┐
│ /Customer/Delete/{id}       │
│ ├── KH đã có đơn hàng       │
│ │   → Báo lỗi FK            │
│ └── OK → Xóa                │
└─────────────────────────────┘
```

---

### 7. Luồng Đăng xuất Admin

```
[Header] → Click "Đăng xuất"
     ↓
[/Admin/Account/Logout]
     ↓
[Session.Remove("Admin")]
     ↓
[Redirect → /Admin/Account/Login]
```

---

## PHẦN III - LUỒNG PHÂN QUYỀN

```
┌─────────────────────────────────────────────┐
│ Truy cập /User/*                            │
├─────────────────────────────────────────────┤
│ • Trang công khai (Home, Product, Cart)     │
│   → Không cần login                         │
│ • /Order/*, /Account/Profile                │
│   → Kiểm tra Session["KhachHang"]           │
│   → Chưa login → Redirect Login             │
└─────────────────────────────────────────────┘

┌─────────────────────────────────────────────┐
│ Truy cập /Admin/*                           │
├─────────────────────────────────────────────┤
│ • /Admin/Account/Login → Trang login        │
│ • /Admin/... → AdminBaseController check    │
│   Session["Admin"]                          │
│   → Chưa login → Redirect Login             │
│   → Đã login → Cho vào                      │
└─────────────────────────────────────────────┘
```

---

## PHẦN IV - MA TRẬN CHỨC NĂNG × VAI TRÒ

| Chức năng                       | Khách vãng lai | KH đã login | Admin |
|---------------------------------|:--------------:|:-----------:|:-----:|
| Xem trang chủ                   |       ✓        |      ✓      |   ✓   |
| Xem danh sách/chi tiết SP       |       ✓        |      ✓      |   ✓   |
| Tìm kiếm SP                     |       ✓        |      ✓      |   ✓   |
| Thêm SP vào giỏ                 |       ✓        |      ✓      |       |
| Xem/sửa giỏ hàng                |       ✓        |      ✓      |       |
| Đặt hàng (Checkout)             |                |      ✓      |       |
| Xem lịch sử đơn hàng            |                |      ✓      |       |
| Xuất hóa đơn (in / lưu PDF)     |                |      ✓      |       |
| Quản lý hồ sơ, đổi MK           |                |      ✓      |       |
| Đăng ký / đăng nhập             |       ✓        |             |       |
| Quản lý Loại SP (CRUD)          |                |             |   ✓   |
| Quản lý SP (CRUD)               |                |             |   ✓   |
| Quản lý đơn hàng                |                |             |   ✓   |
| Xem đơn đã bán ra + xuất HĐ     |                |             |   ✓   |
| Quản lý khách hàng              |                |             |   ✓   |
| Xem dashboard thống kê          |                |             |   ✓   |

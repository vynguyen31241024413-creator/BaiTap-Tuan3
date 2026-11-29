# Movie Store - ASP.NET Core MVC

Bài tập cá nhân môn Phát triển ứng dụng Thương mại điện tử, Đại học Kinh tế TP.HCM (UEH).

Sinh viên: Nguyễn Phương Vy - MSSV 31241024413
Giảng viên: TS Nguyễn Mạnh Tuấn

## 1. Mục tiêu website

Movie Store mô phỏng một cửa hàng trực tuyến bán sản phẩm phim. Người dùng xem danh sách phim, tìm kiếm, lọc theo thể loại, xem chi tiết, thêm vào giỏ hàng, thanh toán và theo dõi lịch sử đơn hàng. Dữ liệu phim (6 sản phẩm, 3 thể loại: Hoạt Hình, Tình Cảm, Phiêu Lưu) do sinh viên tự nhập, không dùng thông tin cá nhân hay thanh toán thật của người khác.

## 2. Công nghệ sử dụng

- .NET 10, ASP.NET Core MVC
- Entity Framework Core (Code First, Migrations) với SQL Server
- ASP.NET Core Identity (đăng ký, đăng nhập)
- Session để lưu giỏ hàng
- SMTP Gmail để gửi email xác nhận đơn hàng
- Bootstrap cho giao diện responsive
- Cơ sở dữ liệu và hosting: Somee.com

## 3. Chức năng

- Quản lý phim (thêm, sửa, xóa, xem) kèm upload hình ảnh vào wwwroot/images, có ảnh mặc định no-image.jpg
- Quản lý thể loại phim (Genres)
- Tìm kiếm theo tên hoặc nội dung, lọc theo thể loại, sắp xếp theo giá và độ mới
- Trang chi tiết sản phẩm
- Giỏ hàng: thêm, xóa, tính lại tổng tiền, hiển thị tóm tắt trên thanh điều hướng
- Checkout: nhập thông tin giao hàng, lưu HoaDon, ChiTietHoaDon, ShippingDetail, gửi email xác nhận
- Lịch sử đơn hàng và chi tiết đơn hàng của người dùng đã đăng nhập
- Đăng ký, đăng nhập bằng Identity

## 4. Cấu trúc thư mục

```
ASP-CORE/
  README.md
  SourceCode/        Mã nguồn ASP.NET Core MVC
    Controllers/
    Models/
    Views/
    Data/
    Migrations/
    Extension/       SessionExtensions, EmailServiceNew
    Validation/
    wwwroot/
    Program.cs
    appsettings.example.json
  Report/
    BaiTap_CaNhan_ASP_CORE_LMS.docx
    images/          Ảnh minh chứng
```

## 5. Cấu hình cơ sở dữ liệu và email

Repository không chứa mật khẩu hay connection string thật. Cách cấu hình:

1. Sao chép `appsettings.example.json` thành `appsettings.json` (file này đã được .gitignore).
2. Thay các giá trị trong dấu `<...>`: `ConnectionStrings:DefaultConnection` (SQL Server, ví dụ database tạo trên Somee), `Email:Address` (Gmail gửi thư) và `Email:AppPassword` (Gmail App Password).
3. Hoặc dùng User Secrets khi chạy máy cá nhân:

```bash
cd SourceCode
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection-string>"
dotnet user-secrets set "Email:Address" "<gmail-address>"
dotnet user-secrets set "Email:AppPassword" "<gmail-app-password>"
```

## 6. Khôi phục package và chạy ứng dụng

Yêu cầu: .NET SDK 10, SQL Server (hoặc database trên Somee), công cụ EF Core.

```bash
cd SourceCode
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run
```

Mở trình duyệt tại địa chỉ hiển thị sau dòng "Now listening on". Trang chủ mặc định là danh sách phim (MoviesController).

## 7. Triển khai

Ứng dụng được publish bằng `dotnet publish -c Release`, nén thư mục publish và upload lên Somee. Thư mục publish, bin, obj không được đưa lên repository.

Link website: http://www.uehptudw31241024413.somee.com/ 
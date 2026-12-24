# Hệ thống quản lý đặt tour du lịch

Đồ án môn Phát triển phần mềm hướng dịch vụ.
Công nghệ: ASP.NET Core Web API, SQL Server (stored procedure), HTML/CSS/JS thuần.

## Chạy lần đầu

1. Trong SSMS, mở và chạy (F5) lần lượt hai file trong thư mục `Database`:
   - `01_DatTour.sql`: tạo CSDL `DatTour`, 13 bảng, dữ liệu mẫu. Chỉ chạy một lần.
   - `02_ThuTuc.sql`: tạo các thủ tục. Chạy lại được nhiều lần, không mất dữ liệu.
2. Mở `cauhinh.json` ở thư mục gốc, sửa `Server=localhost` thành tên trong ô "Server name" của SSMS nếu khác. Dấu `\` phải viết thành hai dấu, ví dụ `Server=.\\SQLEXPRESS`. Cả ba project dùng chung file này.
3. Mở `DatTour.sln` bằng Visual Studio 2022 (17.8 trở lên), chờ tải thư viện NuGet.
4. Bấm chuột phải vào Solution > **Configure Startup Projects** > **Multiple startup projects**, đặt **Gateway**, **AdminAPI**, **NguoiDungAPI** là **Start**, rồi bấm Ctrl+F5.

Không dùng Visual Studio thì bấm đúp `chay-tat-ca.bat`.

| Project | Địa chỉ | Nhiệm vụ |
|---|---|---|
| Gateway | http://localhost:5000 | Trang web, đăng nhập, chuyển tiếp API |
| AdminAPI | http://localhost:5001/swagger | API cho nhân viên và Admin |
| NguoiDungAPI | http://localhost:5002/swagger | API cho khách |

## Kiến trúc

```
Trình duyệt, Postman
        |
     Gateway (Ocelot)  -- POST /api/login: đăng nhập, cấp token
      /            \
/api-admin/...   /api-nguoidung/...
   AdminAPI        NguoiDungAPI
      \            /
   BLL -> DAL -> stored procedure -> CSDL DatTour
```

```
Gateway/        ocelot.json (bảng định tuyến), JwtMiddleware (đăng nhập), wwwroot (giao diện)
AdminAPI/       Controllers cho nhân viên và Admin
NguoiDungAPI/   Controllers cho khách
Common/         phần cài đặt chung: đọc cấu hình, JWT, Swagger, xử lý lỗi
BLL/            xử lý nghiệp vụ
DAL/            gọi stored procedure qua DatabaseHelper
Model/          các lớp dữ liệu, tên thuộc tính trùng tên cột
Database/       script SQL
Postman/        bộ test API
uploads/        ảnh tour tải lên, tự tạo khi chạy
```

## Thêm một chức năng mới

1. Viết thủ tục trong `Database/02_ThuTuc.sql` và chạy lại file.
2. Thêm lớp dữ liệu vào `Model` nếu cần.
3. Thêm hàm vào Interface và Repository trong `DAL`.
4. Thêm hàm vào Interface và Business trong `BLL`. Lớp mới thì đăng ký ở `AddBusiness` trong `Common/ServiceSetup.cs`.
5. Thêm hàm vào Controller của `AdminAPI` hoặc `NguoiDungAPI`.
6. Controller mới của `NguoiDungAPI` thì thêm một route vào `Gateway/ocelot.json`. `AdminAPI` đã có route chung.

## Giao diện

- `Gateway/wwwroot/js/menu.js` khai báo mọi trang, vai trò được xem và vị trí trên menu.
- `Gateway/wwwroot/js/layout.js` dựng đầu trang, menu, chân trang và chặn người không có quyền. File `.html` chỉ chứa phần nội dung.
- Trang có `todo` trong `menu.js` là trang chưa làm. Làm xong thì xóa `todo` và đổi file script của trang đó.
- Ẩn menu chỉ để dễ dùng; quyền thật do Gateway và API kiểm tra.

## Đăng nhập và phân quyền

- Đăng nhập tại Gateway (`POST /api/login`) nhận token JWT, hiệu lực 60 phút, gửi kèm trong header `Authorization: Bearer <token>`.
- Gateway chặn yêu cầu không có token hợp lệ. Mỗi API tự kiểm tra lại token, vai trò và tài khoản, nên gọi thẳng vào API cũng không vượt quyền được.
- Mật khẩu lưu dạng băm bcrypt.
- Tài khoản bị khóa hoặc đổi vai trò thì token cũ mất hiệu lực ngay.
- `AppSettings:Secret` chỉ dùng khi phát triển, đưa lên máy chủ thật phải đổi khóa khác.

## Google Maps

- Không cần cài gì: trang chi tiết tour nhúng bản đồ từng điểm và có link mở cả hành trình trong Google Maps.
- Muốn hiện mọi điểm trên một bản đồ: tạo khóa **Maps JavaScript API** trong Google Cloud Console (cần tài khoản thanh toán), điền vào `GoogleMaps:ApiKey` trong `cauhinh.json`, và giới hạn khóa theo địa chỉ `http://localhost:5000/*`.
- Tọa độ nhập ở trang soạn tour, trong phần Lịch trình.

## Test bằng Postman

Chạy cả ba project, Import file `Postman/DatTour.postman_collection.json`, bấm vào tên bộ test rồi chọn Run.

## Lỗi hay gặp

| Hiện tượng | Cách xử lý |
|---|---|
| "Hệ thống đang gặp lỗi" | Xem chi tiết ở cửa sổ đen. Thường do sai tên máy chủ SQL hoặc chưa chạy đủ 2 file SQL |
| "Dịch vụ đang tạm dừng" hoặc mã 502 | AdminAPI hoặc NguoiDungAPI chưa chạy, xem lại bước 4 |
| Tour mẫu không có ảnh | Dữ liệu mẫu không kèm ảnh. Vào Tour > bấm tên tour > tải ảnh của bạn lên |
| "Could not find stored procedure" | Chạy lại `02_ThuTuc.sql` |
| "There is already an object named" khi chạy file 01 | CSDL đã có, bỏ qua |
| "address already in use" | Project đang chạy ở cửa sổ khác, đóng cửa sổ đó |

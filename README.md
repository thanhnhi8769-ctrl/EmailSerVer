# Secure Mail Terminal - Gửi email qua Gmail (C# WinForms)

Bài tập lý thuyết **NT106.R14 - Bài tập truyền thông với Email Server** (UIT).

- Sinh viên: Tô Thị Thanh Nhi - 25521332

Ứng dụng Windows Forms gửi email **tiếng Việt có dấu** kèm **tệp đính kèm** qua máy chủ Gmail (`smtp.gmail.com:587`, STARTTLS).

<p align="center">
  <img src="images/giao-dien.png" width="380" alt="Giao diện chương trình">
  &nbsp;&nbsp;
  <img src="images/gui-thanh-cong.png" width="380" alt="Gửi thành công">
</p>
<p align="center"><i>Giao diện trước khi gửi (trái) và thông báo gửi thành công (phải)</i></p>

## Tính năng

- Gửi thư qua Gmail bằng `System.Net.Mail.SmtpClient` (`EnableSsl = true`).
- Tiêu đề, nội dung và tên tệp đính kèm mã hóa UTF-8, hiển thị đúng tiếng Việt.
- Chọn tệp đính kèm bằng hộp thoại.
- Kiểm tra dữ liệu trước khi gửi: ô trống, sai định dạng email.
- Gửi trong `Task.Run` nên giao diện không bị treo; thanh trạng thái hiển thị sẵn sàng, đang gửi, thành công hoặc thất bại.
- Thông báo lỗi kèm lý do gốc (`InnerException`).
- Giao diện nền tối kiểu high-tech, vẽ bằng GDI+ (không dùng tệp ảnh ngoài).

## Yêu cầu

- Windows 10/11
- Visual Studio bản mới có hỗ trợ solution `.slnx` (workload **.NET desktop development**), hoặc .NET SDK
- Tài khoản Gmail đã bật xác minh 2 bước và có **App password**

## Tạo App password

Gmail không cho đăng nhập bằng mật khẩu tài khoản Google ở ứng dụng bên ngoài.

1. Bật **Xác minh 2 bước** cho tài khoản Google.
2. Vào https://myaccount.google.com/apppasswords
3. Tạo một App password (ví dụ đặt tên `emailserver`) và lưu lại dãy 16 ký tự.
4. Xóa App password sau khi dùng xong.

## Chạy chương trình

Cách 1 - Visual Studio:

1. Mở file `EmailServer.slnx`.
2. Nhấn `Ctrl + F5` (Start Without Debugging).

Cách 2 - dòng lệnh (trong thư mục chứa `EmailServer.csproj`):

```
dotnet run --project EmailServer.csproj
```

## Cách sử dụng

1. Nhập **Gmail** gửi và **App password** (khoảng trắng được tự động bỏ).
2. Nhập **Người nhận**, **Tiêu đề**, **Nội dung**.
3. (Tùy chọn) Bấm **Chọn tệp đính kèm**.
4. Bấm **GỬI**.

Thư nhận được có tiếng Việt hiển thị đúng và kèm tệp đính kèm:

<p align="center">
  <img src="images/thu-nhan-duoc.png" width="640" alt="Thư nhận được">
</p>

## Cấu trúc mã nguồn

| Tệp | Nội dung |
|---|---|
| `Form1.cs` | Xử lý sự kiện, kiểm tra dữ liệu, dựng thư UTF-8, gửi qua SmtpClient, vẽ giao diện |
| `Form1.Designer.cs` | Khai báo các control của giao diện |
| `Form1.resx` | Tài nguyên của form |
| `Program.cs` | Điểm vào của ứng dụng |
| `EmailServer.csproj`, `EmailServer.slnx` | Project và solution của Visual Studio |
| `images/` | Ảnh minh họa dùng trong README |

## Test case

| Mã | Mô tả | Kết quả mong đợi |
|---|---|---|
| TC3.1 | Gửi thư tiếng Việt, đính kèm `.docx` | Gửi thành công, thư nhận được đúng tiếng Việt |
| TC3.2 | Đính kèm ảnh `.png` | Gửi thành công |
| TC3.3 | Đính kèm `.pdf` | Gửi thành công |
| TC3.4 | Tên tệp đính kèm có dấu tiếng Việt | Tên tệp hiển thị đúng |
| TC3.5 | Để trống Gmail gửi | "Vui lòng nhập Gmail gửi!" |
| TC3.6 | Để trống App password | "Vui lòng nhập App password!" |
| TC3.7 | Để trống người nhận | "Vui lòng nhập email người nhận!" |
| TC3.8 | Người nhận sai định dạng (`abc`) | "Email người nhận không hợp lệ!" |
| TC3.9 | Sai App password | Báo lỗi gửi thất bại, thanh trạng thái đỏ |
| TC3.10 | Không có kết nối mạng | Báo lỗi gửi thất bại ("No such host is known.") |

Kết quả: **10/10 test case đạt**.

### Các trường hợp gửi thành công (TC3.1 - TC3.4)

<table>
  <tr>
    <th>Test case</th><th>Gửi thành công</th><th>Thư nhận được</th>
  </tr>
  <tr>
    <td align="center"><b>TC3.1</b><br>Đính kèm <code>.docx</code></td>
    <td align="center"><img src="images/gui-thanh-cong.png" width="300"></td>
    <td align="center"><img src="images/thu-nhan-duoc.png" width="420"></td>
  </tr>
  <tr>
    <td align="center"><b>TC3.2</b><br>Đính kèm ảnh <code>.png</code></td>
    <td align="center"><img src="images/tc3-2-gui.png" width="300"></td>
    <td align="center"><img src="images/tc3-2-thu.png" width="420"></td>
  </tr>
  <tr>
    <td align="center"><b>TC3.3</b><br>Đính kèm <code>.pdf</code></td>
    <td align="center"><img src="images/tc3-3-gui.png" width="300"></td>
    <td align="center"><img src="images/tc3-3-thu.png" width="420"></td>
  </tr>
  <tr>
    <td align="center"><b>TC3.4</b><br>Tên tệp tiếng Việt</td>
    <td align="center"><img src="images/tc3-4-gui.png" width="300"></td>
    <td align="center"><img src="images/tc3-4-thu.png" width="420"></td>
  </tr>
</table>

### Các trường hợp lỗi (TC3.5 - TC3.10)

<table>
  <tr>
    <td align="center"><img src="images/tc3-5-trong-gmail.png" width="260"><br><sub>TC3.5 - Trống Gmail</sub></td>
    <td align="center"><img src="images/tc3-6-trong-app-password.png" width="260"><br><sub>TC3.6 - Trống App password</sub></td>
    <td align="center"><img src="images/tc3-7-trong-nguoi-nhan.png" width="260"><br><sub>TC3.7 - Trống người nhận</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="images/tc3-8-sai-dinh-dang.png" width="260"><br><sub>TC3.8 - Sai định dạng email</sub></td>
    <td align="center"><img src="images/tc3-9-sai-app-password.png" width="260"><br><sub>TC3.9 - Sai App password</sub></td>
    <td align="center"><img src="images/tc3-10-mat-mang.png" width="260"><br><sub>TC3.10 - Mất mạng</sub></td>
  </tr>
</table>

## Bảo mật

- Mã nguồn **không chứa** mật khẩu; App password được nhập khi chạy và hiển thị dạng ẩn ký tự.
- Không commit App password lên GitHub.

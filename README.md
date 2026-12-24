# Quản lý rạp chiếu phim

Bản thực hành 02 · C# WinForms · .NET 10 · EF Core · SQL Server

Luồng demo chính là **thêm phim → tạo phòng và ghế → xếp suất chiếu → mở quầy vé → xem doanh thu theo phim**. Ứng dụng lưu dữ liệu trên máy qua SQL Server. Trên CSDL mới, nhóm có thể nhập bộ dữ liệu demo bên dưới. Với dữ liệu từ mốc 01, ứng dụng chỉ bổ sung hai bảng Ve và ThanhToan.

## Chạy trên Windows

1. Cài .NET 10 SDK, Visual Studio hỗ trợ .NET 10 với workload **.NET desktop development** và SQL Server Express LocalDB. Nếu máy đã có một SQL Server khác, có thể dùng máy chủ đó ở bước 3.
2. Clone repo hoặc tải **Code → Download ZIP** rồi giải nén. Mở **QuanLyRapChieuPhim.sln** ở thư mục gốc. Lần đầu cần kết nối Internet để Visual Studio khôi phục các gói NuGet.
3. Cấu hình mặc định dùng Windows Authentication, máy chủ `(localdb)\MSSQLLocalDB` và cơ sở dữ liệu mới `QuanLyRapChieuPhim`. Nếu dùng SQL Server Express, mở `RapChieuPhim.View/App.config` rồi đổi giá trị sau `Server=` thành tên instance của máy, ví dụ `.\SQLEXPRESS`. Tài khoản Windows cần quyền tạo cơ sở dữ liệu này hoặc được cấp quyền tạo bảng trong một cơ sở dữ liệu trống dành riêng cho đồ án.
4. Nhấp phải **RapChieuPhim.View**, chọn **Set as Startup Project**, rồi nhấn **F5**. Lần mở đầu, ứng dụng áp dụng các migration còn thiếu (`KhoiTao` và `BanVe`). Các lần mở sau dùng lại dữ liệu đã lưu.
5. Nếu dùng dòng lệnh, mở Terminal ở thư mục chứa solution và chạy:

   ```powershell
   dotnet build QuanLyRapChieuPhim.sln
   dotnet run --project RapChieuPhim.View
   ```

Nếu báo lỗi kết nối, có thể kiểm tra LocalDB bằng `sqllocaldb info MSSQLLocalDB`. Nếu vừa thay đổi App.config trong Visual Studio, dừng ứng dụng rồi nhấn F5 để nạp lại cấu hình. Nút **Tải lại** dùng sau khi khởi động lại SQL Server hoặc khi một cửa sổ khác vừa cập nhật dữ liệu.

## Thử trong 5 phút

Chọn cùng một ngày trong tương lai cho các suất trong bảng dưới đây.

| Bước | Thao tác | Kết quả cần thấy |
|---|---|---|
| 1 | Tab Phim → thêm phim “Chuyến tàu đêm”, 90 phút. | Bảng phim có một dòng, thời lượng 90. |
| 2 | Tab Phòng và ghế → tạo “Phòng 01”, 3 hàng, 4 ghế mỗi hàng → chọn phòng → Xem sơ đồ ghế. | Hiện 12 ghế từ A1 đến C4. |
| 3 | Tab Lịch chiếu → chọn phim trên, Phòng 01, 18:00 → Thêm suất chiếu. | Giờ kết thúc là 19:30. |
| 4 | Vẫn tại Phòng 01, thêm suất bắt đầu 19:00. | Báo trùng lịch. Bảng vẫn có một suất. |
| 5 | Thêm suất tiếp theo ở Phòng 01 lúc 19:30. | Lưu được hai suất liền nhau. |
| 6 | Tạo Phòng 02, xếp suất lúc 18:00 ở phòng này. | Lưu được suất cùng giờ ở phòng khác. |
| 7 | Tab Phim → chọn phim đã xếp lịch → Xóa dòng chọn → xác nhận. | Hiện thông báo phim đã có suất. Dữ liệu còn nguyên. |
| 8 | Đóng ứng dụng và mở lại. | Hai phòng, danh sách ghế và ba suất vừa nhập vẫn còn. |
| 9 | Tab Lịch chiếu → đánh dấu ô Ngày chiếu, chọn ngày đã xếp → Lọc. | Chỉ còn các suất của ngày đó. Bỏ lọc để xem lại tất cả. |
| 10 | Chọn suất ở Phòng 02 → Sửa dòng chọn → đổi giờ → Lưu thay đổi. Sau đó Xóa dòng chọn. | Suất chưa có vé sửa và xóa được. |
| 11 | Tab Phòng và ghế → đổi tên Phòng 02, rồi xóa phòng này. | Phòng và ghế bị xóa cùng nhau. Phòng 01 đã có suất nên không xóa được. |

Để thử việc sửa, chọn dòng phim rồi bấm **Sửa dòng chọn**, nhập thời lượng mới và bấm **Lưu thay đổi**. Các suất đã xếp giữ nguyên giờ kết thúc. Suất tạo sau đó dùng thời lượng mới. Để thử việc xóa thành công, thêm một phim khác và xóa trước khi xếp lịch cho phim đó.

## Cấu trúc và nơi đọc mã nguồn

Bốn project, gọi một chiều: **View → Business → DAL**. Cả ba cùng dùng **Entities**.

| Project | Loại | Vai trò |
|---|---|---|
| RapChieuPhim.Entities | Library | Lớp thực thể kèm Data Annotations và các dòng dữ liệu để hiển thị. |
| RapChieuPhim.DAL | Library | DbContext, migration và truy vấn EF Core. |
| RapChieuPhim.Business | Library | Quy tắc nghiệp vụ, kiểm tra dữ liệu, phạm vi giao dịch. |
| RapChieuPhim.View | Windows app | Form, UserControl và cấu hình DI trong Program.cs. |

Mỗi chức năng có một tệp riêng ở từng tầng:

| Chức năng | View | Business | DAL |
|---|---|---|---|
| Phim | UcPhim.cs | PhimService.cs | PhimDal.cs |
| Lịch chiếu | UcLichChieu.cs | LichChieuService.cs | LichChieuDal.cs |
| Doanh thu | UcDoanhThu.cs | DoanhThuService.cs, XuatExcel.cs | DoanhThuDal.cs |
| Phòng và ghế | UcPhong.cs, FrmSoDoGhe.cs | PhongService.cs | PhongDal.cs |
| Đặt vé, bán vé | FrmQuayVe.cs | QuayVeService.cs | QuayVeDal.cs |

Ví dụ khi xếp suất: `UcLichChieu.btnLuu_Click` → `RapService.LuuSuatAsync` (kiểm tra giờ, tính giờ kết thúc, mở giao dịch) → `RapDal.TrungLichAsync` và `LuuSuatAsync`.

**Mô hình dữ liệu hiện tại.** Một phòng có nhiều ghế. Một phim có nhiều suất chiếu. Mỗi suất thuộc một phòng và chiếu một phim. Tổ hợp phòng và ký hiệu ghế là duy nhất. Khi xếp suất, hai khoảng thời gian trùng nhau nếu suất cũ bắt đầu trước lúc suất mới kết thúc và suất mới bắt đầu trước lúc suất cũ kết thúc.

## Đặt vé, bán vé và thống kê

1. Chọn một dòng trong bảng **Lịch chiếu**, bấm **Quầy vé của suất**. Chọn ghế A1, nhập tên An và giá 70.000 đồng, bấm **Đặt ghế**. Đóng cửa sổ và mở tab **Doanh thu theo phim**. Phim vừa tạo có 0 vé bán và 0 đồng.
2. Mở lại đúng suất, chọn A1 và bấm **Bán vé**. Kiểm tra số tiền và xác nhận thu tiền. Với ghế đã đặt, quầy dùng tên và giá đã lưu. Với ghế trống, có thể bán trực tiếp.
3. Bán trực tiếp A2 với giá 70.000 đồng. Đặt A3 cho Bình. Tab doanh thu hiển thị **2 vé và 140.000 đồng**. Hủy đặt A3, ghế trở lại trạng thái trống và tổng tiền giữ nguyên.
4. Mở hai cửa sổ ứng dụng trên cùng CSDL, vào cùng một suất và cùng chọn một ghế trống. Bán ở quầy thứ nhất rồi thử bán tại quầy còn lại. Quầy thứ hai phải hiển thị trạng thái mới, doanh thu chỉ tăng một lần.
5. Chọn suất khác trong cùng phòng. A1 có thể bán nếu suất đó vẫn còn trống.

Quy ước cho bản thử: mỗi lần giao dịch xử lý một ghế. Nhân viên nhập giá lúc đặt hoặc bán trực tiếp; 70.000 đồng là giá gợi ý có thể sửa. Nhân viên hủy thủ công vé đang đặt. Khi suất bắt đầu, quầy ngừng nhận đặt và bán. Các vé đang đặt chưa thanh toán không tạo doanh thu.

Tab **Doanh thu theo phim** lọc được theo ngày thu tiền. Nút **Xuất Excel** lưu đúng khoảng ngày đang chọn ra tệp .xlsx (thư viện ClosedXML, máy không cần cài Excel).

## Đọc code theo yêu cầu của cô

- **Dependency injection.** Đọc Program.cs của View. Container đăng ký IRapService và cách mở một IRapDal mới. Các UserControl nhận IRapService qua constructor, FrmChinh nhận các UserControl. Mỗi nghiệp vụ mở một phiên DAL và giải phóng DbContext khi kết thúc.
- **Bất đồng bộ.** Từ sự kiện Click, theo lời gọi có await xuống Business rồi tới truy vấn EF Core hoặc SaveChangesAsync. Các hàm tính giờ, đổi trạng thái điều khiển và vẽ ghế chạy đồng bộ.
- **Transaction nhiều bảng.** Trong QuayVeService.cs, GhiNhanVeAsync mở giao dịch Serializable. Bán trực tiếp thêm Ve rồi thêm ThanhToan. Nếu bước hai lỗi, việc giải phóng transaction chưa commit hoàn tác cả hai. Tạo phòng và xóa phòng ghi trên hai bảng Phong và Ghe cũng dùng một transaction.
- **Phần nhóm tự viết.** KiemTraDuLieu.cs kiểm tra dữ liệu bằng if. XuLyChuoi.cs cắt khoảng trắng và tìm từ khóa. DoanhThuService.cs đếm vé, cộng tiền bằng vòng lặp. LINQ chỉ dùng ở DAL để truy vấn CSDL.
- **Data Annotations.** [Required], [StringLength] trên entity cho EF Core biết cấu trúc cột.
- **Điều khiển.** SelectedItem của ComboBox cung cấp đối tượng phim/phòng, CurrentRow.DataBoundItem của DataGridView xác định suất/ghế được chọn. NumericUpDown giới hạn giá. Click phát sinh nghiệp vụ, CurrentCellChanged bật hoặc khóa các nút đúng trạng thái.
- **Đọc doanh thu.** DAL (LayVeDaThuAsync) đi từ ThanhToan qua Ve và SuatChieu để lấy phim và giá. Business (LayDoanhThuAsync) đếm vé và cộng tiền cho từng phim. Khóa chính ThanhToan.VeId cho phép tối đa một khoản thu trên một vé.

## Kiểm thử với LocalDB

Thư mục KiemThu là chương trình kiểm thử riêng, nằm ngoài solution ba tầng. Trên Windows, tại thư mục chứa solution, chạy:

```powershell
dotnet run --project KiemThu
```

Nếu dùng instance SQL Express riêng, chạy `dotnet run --project KiemThu -- ".\SQLEXPRESS"`. Bài kiểm thử tự tạo CSDL tên Rap_Test_ kèm mã ngẫu nhiên và dọn CSDL thử sau khi chạy. Nó thử nâng cấp từ mốc 01, trùng lịch, đặt và bán, chống bán lặp, doanh thu, giao dịch lỗi giữa hai bước và hai quầy tranh ghế, tìm kiếm, sửa và xóa suất, đổi tên và xóa phòng, doanh thu theo ngày. Mỗi dòng OK là một ca đã đạt trên máy chạy; lỗi trả về báo hiệu nhóm cần kiểm tra trước khi demo.

GitHub Actions cũng build solution và chạy bài kiểm thử này trên Windows với LocalDB cho mỗi pull request (`.github/workflows/kiem-thu.yml`).

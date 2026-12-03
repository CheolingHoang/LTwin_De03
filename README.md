# LTWin - Đề 03 (Tool Xuất Bài Thi Web & Desktop)

Công cụ tạo thư mục bài thi đổi tên sẵn (`<HoTen_MSSV>/De03.sln`, `QLSach_ThiWinform_2026.sql`, `packages/EntityFramework.6.5.1`) và nén thành `.zip`, chạy trực tiếp trên web qua GitHub Pages hoặc bằng file `Tool_De03.exe` trên Windows.

## Cách bật link Web trên GitHub Pages

1. Đẩy repository này lên GitHub (nhánh `main`).
2. Vào **Settings → Pages** trên repository GitHub:
   - Chọn **Source: GitHub Actions** (đã cấu hình sẵn tại `.github/workflows/pages.yml`), hoặc chọn **Deploy from a branch** → `main` → `/docs`.
3. Link chạy trực tiếp sẽ có dạng:
   `https://<ten-tai-khoan>.github.io/<ten-repo>/`

## Cách hoạt động khi chạy trên máy khác

- **Web (`docs/`)**: Cho phép nhập tên thư mục muốn xuất, tùy chọn `SQL Server` cho `App.config`, rồi tải về `<TenThuMuc>.zip` (hoặc xuất thẳng ra thư mục trên Chrome/Edge).
- **Tự động kết nối CSDL trong Visual Studio**: `De03` đã tích hợp `De03/Models/DatabaseBootstrapper.cs`. Khi giải nén và chạy `De03.sln` trong Visual Studio (F5), ứng dụng sẽ tự động dò các SQL Server / LocalDB khả dụng (`.\SQLEXPRESS`, `.`, instance trong Registry, `(localdb)\MSSQLLocalDB`, ...), tự tạo CSDL `QLSach_ThiWinform_2026`, tạo bảng `TheLoai` / `Sach` và nạp dữ liệu mẫu nếu chưa có.
- **Desktop (`Tool_De03.exe`)**: Phiên bản Windows độc lập có thêm bước kiểm tra/tạo CSDL trực tiếp trước khi mở Visual Studio. Build lại bằng `powershell -ExecutionPolicy Bypass -File ToolSource\BuildTool.ps1`.

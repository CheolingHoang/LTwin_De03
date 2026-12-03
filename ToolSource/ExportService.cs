using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;

namespace ToolXuatBaiDe03
{
    public sealed class ExportResult
    {
        public string TargetDir { get; set; }
        public string TargetZip { get; set; }
        public string SqlServerUsed { get; set; }
        public bool DatabaseReady { get; set; }
        public string DatabaseStatusMessage { get; set; }
    }

    public static class ExportService
    {
        private const string PayloadResourceName = "De03Payload.zip";

        public static ExportResult ExportSubmission(
            string folderName,
            string outputDir,
            bool overwrite,
            bool setupDatabase = true,
            string preferredSqlServer = null,
            Action<string> reportProgress = null)
        {
            string cleanFolderName = (folderName ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanFolderName))
            {
                throw new ArgumentException("Vui lòng nhập tên thư mục chính.");
            }

            if (cleanFolderName == "." || cleanFolderName == ".." || cleanFolderName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArgumentException("Tên thư mục chứa ký tự không hợp lệ cho tên thư mục Windows.");
            }

            string cleanOutputDir = (outputDir ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanOutputDir))
            {
                throw new ArgumentException("Vui lòng chọn thư mục lưu kết quả.");
            }

            string fullOutputDir = Path.GetFullPath(cleanOutputDir);
            Directory.CreateDirectory(fullOutputDir);

            string targetDir = Path.GetFullPath(Path.Combine(fullOutputDir, cleanFolderName));
            string targetZip = Path.GetFullPath(Path.Combine(fullOutputDir, cleanFolderName + ".zip"));

            string selfLocation = Assembly.GetExecutingAssembly().Location;
            if (!string.IsNullOrEmpty(selfLocation))
            {
                string fullSelfPath = Path.GetFullPath(selfLocation);
                string targetDirPrefix = targetDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
                if (fullSelfPath.StartsWith(targetDirPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "Tool đang nằm bên trong thư mục đích nên không thể tự xóa chính nó. Vui lòng chọn thư mục lưu kết quả khác.");
                }
            }

            bool dirExists = Directory.Exists(targetDir);
            bool zipExists = File.Exists(targetZip);
            if ((dirExists || zipExists) && !overwrite)
            {
                throw new InvalidOperationException(
                    "Đã tồn tại '" + cleanFolderName + "' hoặc '" + cleanFolderName + ".zip' tại thư mục lưu. Hãy bật tùy chọn ghi đè hoặc đổi tên khác.");
            }

            // Step A: Setup Database on SQL Server if enabled
            string sqlServerUsed = null;
            bool databaseReady = false;
            string databaseStatusMessage;

            if (setupDatabase)
            {
                reportProgress?.Invoke("Đang phát hiện SQL Server và khởi tạo CSDL...");
                DatabaseSetupResult dbResult = SqlServerHelper.EnsureDatabaseReady(preferredSqlServer, reportProgress);
                databaseReady = dbResult.Success;
                sqlServerUsed = dbResult.ServerUsed;
                databaseStatusMessage = dbResult.Message;
            }
            else
            {
                databaseStatusMessage = "Đã bỏ qua bước khởi tạo CSDL theo tùy chọn người dùng.";
                if (!SqlServerHelper.IsAutoDetect(preferredSqlServer))
                {
                    sqlServerUsed = preferredSqlServer.Trim();
                }
            }

            if (dirExists)
            {
                reportProgress?.Invoke("Đang xóa thư mục cũ...");
                Directory.Delete(targetDir, true);
            }

            if (zipExists)
            {
                File.Delete(targetZip);
            }

            // Step B: Extract De03Payload.zip
            reportProgress?.Invoke("Đang giải nén tài nguyên bài thi...");
            Directory.CreateDirectory(targetDir);

            using (Stream payloadStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(PayloadResourceName))
            {
                if (payloadStream == null)
                {
                    throw new InvalidOperationException("Không tìm thấy tài nguyên nhúng De03Payload.zip.");
                }

                string targetRootPrefix = targetDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
                using (var archive = new ZipArchive(payloadStream, ZipArchiveMode.Read))
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string relativePath = entry.FullName.Replace('/', Path.DirectorySeparatorChar);
                        string destinationPath = Path.GetFullPath(Path.Combine(targetDir, relativePath));
                        if (!destinationPath.StartsWith(targetRootPrefix, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new IOException("Đường dẫn trong gói tài nguyên không hợp lệ.");
                        }

                        if (string.IsNullOrEmpty(entry.Name))
                        {
                            Directory.CreateDirectory(destinationPath);
                        }
                        else
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));
                            entry.ExtractToFile(destinationPath, true);
                        }
                    }
                }
            }

            // Step C: Patch App.config (and De03.exe.config if present) BEFORE zipping
            string serverForConfig = !string.IsNullOrWhiteSpace(sqlServerUsed)
                ? sqlServerUsed
                : (!SqlServerHelper.IsAutoDetect(preferredSqlServer) ? preferredSqlServer.Trim() : null);

            if (!string.IsNullOrWhiteSpace(serverForConfig))
            {
                reportProgress?.Invoke("Đang cập nhật chuỗi kết nối App.config...");
                string appConfigPath = Path.Combine(targetDir, "De03", "App.config");
                SqlServerHelper.UpdateAppConfig(appConfigPath, serverForConfig);

                string exeConfigPath = Path.Combine(targetDir, "De03", "bin", "Debug", "De03.exe.config");
                SqlServerHelper.UpdateAppConfig(exeConfigPath, serverForConfig);
            }

            // Step D: Create ZIP archive AFTER App.config is patched
            reportProgress?.Invoke("Đang nén thành file .zip sẵn sàng nộp bài...");
            ZipFile.CreateFromDirectory(targetDir, targetZip, CompressionLevel.Optimal, true, Encoding.UTF8);

            reportProgress?.Invoke("Hoàn tất!");
            return new ExportResult
            {
                TargetDir = targetDir,
                TargetZip = targetZip,
                SqlServerUsed = sqlServerUsed,
                DatabaseReady = databaseReady,
                DatabaseStatusMessage = databaseStatusMessage
            };
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml.Linq;
using Microsoft.Win32;

namespace ToolXuatBaiDe03
{
    public sealed class DatabaseSetupResult
    {
        public bool Success { get; set; }
        public string ServerUsed { get; set; }
        public string DatabaseName { get; set; }
        public int TheLoaiCount { get; set; }
        public int SachCount { get; set; }
        public string Message { get; set; }
        public bool DatabaseCreated { get; set; }
    }

    public static class SqlServerHelper
    {
        public const string DefaultDatabaseName = "QLSach_ThiWinform_2026";
        public const string AutoDetectLabel = "(Tự động phát hiện)";

        private const string SchemaAndSeedSql = @"
IF OBJECT_ID(N'dbo.TheLoai', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TheLoai
    (
        MaTL CHAR(2) NOT NULL PRIMARY KEY,
        TenTL NVARCHAR(30) NOT NULL
    );
END;

IF OBJECT_ID(N'dbo.Sach', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sach
    (
        MaSach CHAR(6) NOT NULL PRIMARY KEY,
        TenSach NVARCHAR(30) NOT NULL,
        NgayXuatBan DATETIME NOT NULL,
        MaTL CHAR(2) NOT NULL,
        CONSTRAINT FK_Sach_TheLoai FOREIGN KEY (MaTL) REFERENCES dbo.TheLoai(MaTL)
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.TheLoai)
BEGIN
    INSERT INTO dbo.TheLoai (MaTL, TenTL) VALUES
        ('KH', N'Khoa học'),
        ('KT', N'Kinh tế'),
        ('NN', N'Ngoại ngữ'),
        ('TH', N'Tin học'),
        ('VH', N'Văn học');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Sach)
BEGIN
    INSERT INTO dbo.Sach (MaSach, TenSach, NgayXuatBan, MaTL) VALUES
        ('S00001', N'Lập trình C# căn bản', '20230515', 'TH'),
        ('S00002', N'Cơ sở dữ liệu SQL Server', '20240120', 'TH'),
        ('S00003', N'Dế Mèn phiêu lưu ký', '20210810', 'VH'),
        ('S00004', N'Tắt đèn', '20200312', 'VH'),
        ('S00005', N'English Grammar in Use', '20221105', 'NN'),
        ('S00006', N'Kinh tế học đại cương', '20230901', 'KT');
END;";

        public static bool IsAutoDetect(string serverInput)
        {
            if (string.IsNullOrWhiteSpace(serverInput))
            {
                return true;
            }

            string trimmed = serverInput.Trim();
            return string.Equals(trimmed, AutoDetectLabel, StringComparison.OrdinalIgnoreCase);
        }

        public static List<string> DiscoverCandidateServers()
        {
            var list = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            AddCandidate(list, seen, @".\SQLEXPRESS");
            AddCandidate(list, seen, ".");

            foreach (string regInstance in DiscoverRegistryInstances())
            {
                AddCandidate(list, seen, regInstance);
            }

            AddCandidate(list, seen, @"(localdb)\MSSQLLocalDB");
            AddCandidate(list, seen, @"(localdb)\ProjectsV13");
            AddCandidate(list, seen, @"(localdb)\v11.0");

            return list;
        }

        public static List<string> ProbeAvailableServers()
        {
            var available = new List<string>();
            foreach (string candidate in DiscoverCandidateServers())
            {
                bool isLocalDb = candidate.IndexOf("localdb", StringComparison.OrdinalIgnoreCase) >= 0;
                int timeout = isLocalDb ? 6 : 2;
                try
                {
                    var builder = new SqlConnectionStringBuilder
                    {
                        DataSource = candidate,
                        InitialCatalog = "master",
                        IntegratedSecurity = true,
                        TrustServerCertificate = true,
                        ConnectTimeout = timeout,
                        Pooling = false
                    };
                    using (var conn = new SqlConnection(builder.ConnectionString))
                    {
                        conn.Open();
                        available.Add(candidate);
                    }
                }
                catch
                {
                    // Skip unreachable instances
                }
            }

            return available;
        }

        public static DatabaseSetupResult EnsureDatabaseReady(string preferredServer, Action<string> reportProgress = null)
        {
            bool explicitServer = !IsAutoDetect(preferredServer);
            List<string> candidates = explicitServer
                ? new List<string> { preferredServer.Trim() }
                : DiscoverCandidateServers();

            var attemptErrors = new List<string>();

            foreach (string candidate in candidates)
            {
                reportProgress?.Invoke("Đang kiểm tra kết nối SQL Server: " + candidate + "...");

                bool isLocalDb = candidate.IndexOf("localdb", StringComparison.OrdinalIgnoreCase) >= 0;
                int timeout = isLocalDb ? 12 : 3;

                try
                {
                    bool dbCreated = false;
                    var masterBuilder = new SqlConnectionStringBuilder
                    {
                        DataSource = candidate,
                        InitialCatalog = "master",
                        IntegratedSecurity = true,
                        TrustServerCertificate = true,
                        ConnectTimeout = timeout,
                        Pooling = false
                    };

                    using (var masterConn = new SqlConnection(masterBuilder.ConnectionString))
                    {
                        masterConn.Open();

                        using (var checkCmd = masterConn.CreateCommand())
                        {
                            checkCmd.CommandText = "SELECT CASE WHEN DB_ID(@dbName) IS NULL THEN 0 ELSE 1 END;";
                            checkCmd.Parameters.AddWithValue("@dbName", DefaultDatabaseName);
                            int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                            dbCreated = exists == 0;
                        }

                        if (dbCreated)
                        {
                            reportProgress?.Invoke("Đang tạo CSDL " + DefaultDatabaseName + " trên " + candidate + "...");
                            using (var createCmd = masterConn.CreateCommand())
                            {
                                createCmd.CommandText = "IF DB_ID(@dbName) IS NULL BEGIN DECLARE @sql NVARCHAR(MAX) = N'CREATE DATABASE ' + QUOTENAME(@dbName); EXEC(@sql); END;";
                                createCmd.Parameters.AddWithValue("@dbName", DefaultDatabaseName);
                                createCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    var dbBuilder = new SqlConnectionStringBuilder
                    {
                        DataSource = candidate,
                        InitialCatalog = DefaultDatabaseName,
                        IntegratedSecurity = true,
                        TrustServerCertificate = true,
                        ConnectTimeout = timeout,
                        Pooling = false
                    };

                    reportProgress?.Invoke("Đang khởi tạo bảng và dữ liệu mẫu trên " + candidate + "...");
                    using (var dbConn = OpenWithRetry(dbBuilder.ConnectionString, 4, 300))
                    {
                        using (var schemaCmd = dbConn.CreateCommand())
                        {
                            schemaCmd.CommandText = SchemaAndSeedSql;
                            schemaCmd.ExecuteNonQuery();
                        }

                        int theLoaiCount;
                        int sachCount;
                        using (var countTlCmd = dbConn.CreateCommand())
                        {
                            countTlCmd.CommandText = "SELECT COUNT(*) FROM dbo.TheLoai;";
                            theLoaiCount = Convert.ToInt32(countTlCmd.ExecuteScalar());
                        }
                        using (var countSachCmd = dbConn.CreateCommand())
                        {
                            countSachCmd.CommandText = "SELECT COUNT(*) FROM dbo.Sach;";
                            sachCount = Convert.ToInt32(countSachCmd.ExecuteScalar());
                        }

                        string actionNote = dbCreated ? "Đã tạo mới CSDL" : "CSDL đã sẵn sàng";
                        return new DatabaseSetupResult
                        {
                            Success = true,
                            ServerUsed = candidate,
                            DatabaseName = DefaultDatabaseName,
                            TheLoaiCount = theLoaiCount,
                            SachCount = sachCount,
                            DatabaseCreated = dbCreated,
                            Message = actionNote + " trên '" + candidate + "' (" + theLoaiCount + " thể loại, " + sachCount + " sách)."
                        };
                    }
                }
                catch (Exception ex)
                {
                    attemptErrors.Add(candidate + ": " + ex.Message);
                }
            }

            string summary = explicitServer
                ? "Không thể kết nối tới SQL Server '" + preferredServer.Trim() + "': " + (attemptErrors.Count > 0 ? attemptErrors[0] : "Lỗi không xác định")
                : "Không tìm thấy SQL Server / LocalDB khả dụng trên máy này. Đã thử: " + string.Join(" | ", attemptErrors);

            return new DatabaseSetupResult
            {
                Success = false,
                ServerUsed = null,
                DatabaseName = DefaultDatabaseName,
                Message = summary
            };
        }

        public static string BuildConnectionString(string serverName, string databaseName = DefaultDatabaseName)
        {
            return "data source=" + serverName.Trim() +
                   ";initial catalog=" + databaseName +
                   ";integrated security=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework";
        }

        public static void UpdateAppConfig(string appConfigPath, string serverName)
        {
            if (string.IsNullOrWhiteSpace(appConfigPath) || !File.Exists(appConfigPath) || string.IsNullOrWhiteSpace(serverName))
            {
                return;
            }

            XDocument doc = XDocument.Load(appConfigPath);
            XElement root = doc.Root;
            if (root == null)
            {
                return;
            }

            XElement connStrings = root.Element("connectionStrings");
            if (connStrings == null)
            {
                return;
            }

            foreach (XElement addElement in connStrings.Elements("add"))
            {
                XAttribute nameAttr = addElement.Attribute("name");
                if (nameAttr != null && string.Equals(nameAttr.Value, "QLSachContext", StringComparison.OrdinalIgnoreCase))
                {
                    addElement.SetAttributeValue("connectionString", BuildConnectionString(serverName));
                }
            }

            using (var writer = new StreamWriter(appConfigPath, false, new UTF8Encoding(false)))
            {
                doc.Save(writer);
            }
        }

        private static SqlConnection OpenWithRetry(string connectionString, int maxAttempts, int delayMs)
        {
            Exception lastException = null;
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                var conn = new SqlConnection(connectionString);
                try
                {
                    conn.Open();
                    return conn;
                }
                catch (Exception ex)
                {
                    conn.Dispose();
                    lastException = ex;
                    if (attempt < maxAttempts)
                    {
                        Thread.Sleep(delayMs);
                    }
                }
            }

            throw lastException;
        }

        private static void AddCandidate(List<string> list, HashSet<string> seen, string server)
        {
            if (string.IsNullOrWhiteSpace(server))
            {
                return;
            }

            string trimmed = server.Trim();
            if (seen.Add(trimmed))
            {
                list.Add(trimmed);
            }
        }

        private static IEnumerable<string> DiscoverRegistryInstances()
        {
            var results = new List<string>();
            RegistryView[] views = new RegistryView[] { RegistryView.Registry64, RegistryView.Registry32 };

            foreach (RegistryView view in views)
            {
                try
                {
                    using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                    using (RegistryKey sqlKey = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL"))
                    {
                        if (sqlKey == null)
                        {
                            continue;
                        }

                        foreach (string valueName in sqlKey.GetValueNames())
                        {
                            if (string.IsNullOrWhiteSpace(valueName))
                            {
                                continue;
                            }

                            if (string.Equals(valueName, "MSSQLSERVER", StringComparison.OrdinalIgnoreCase))
                            {
                                results.Add(".");
                            }
                            else
                            {
                                results.Add(@".\" + valueName.Trim());
                            }
                        }
                    }
                }
                catch
                {
                    // Ignore inaccessible registry hives
                }
            }

            return results;
        }
    }
}

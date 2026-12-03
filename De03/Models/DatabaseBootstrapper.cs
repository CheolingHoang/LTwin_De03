using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.Win32;

namespace De03.Models
{
    public static class DatabaseBootstrapper
    {
        private const string DefaultDatabaseName = "QLSach_ThiWinform_2026";
        private static readonly object SyncLock = new object();
        private static string _resolvedConnectionString;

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

        public static string GetWorkingConnectionString()
        {
            if (!string.IsNullOrEmpty(_resolvedConnectionString))
            {
                return _resolvedConnectionString;
            }

            lock (SyncLock)
            {
                if (!string.IsNullOrEmpty(_resolvedConnectionString))
                {
                    return _resolvedConnectionString;
                }

                string rawConfig = null;
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["QLSachContext"];
                if (settings != null)
                {
                    rawConfig = settings.ConnectionString;
                }

                SqlConnectionStringBuilder configuredBuilder = null;
                string configuredServer = null;
                string databaseName = DefaultDatabaseName;
                bool hasCustomSqlAuth = false;

                if (!string.IsNullOrWhiteSpace(rawConfig))
                {
                    try
                    {
                        configuredBuilder = new SqlConnectionStringBuilder(rawConfig);
                        if (!string.IsNullOrWhiteSpace(configuredBuilder.DataSource))
                        {
                            configuredServer = configuredBuilder.DataSource.Trim();
                        }

                        if (!string.IsNullOrWhiteSpace(configuredBuilder.InitialCatalog))
                        {
                            databaseName = configuredBuilder.InitialCatalog.Trim();
                        }

                        hasCustomSqlAuth = !configuredBuilder.IntegratedSecurity;
                    }
                    catch
                    {
                        configuredBuilder = null;
                    }
                }

                List<string> candidates = BuildCandidateServers(configuredServer);
                List<string> attemptErrors = new List<string>();

                foreach (string candidate in candidates)
                {
                    bool useConfiguredAuth = hasCustomSqlAuth &&
                                             configuredBuilder != null &&
                                             !string.IsNullOrEmpty(configuredServer) &&
                                             string.Equals(candidate, configuredServer, StringComparison.OrdinalIgnoreCase);

                    string workingConn;
                    string error;
                    if (TryEnsureDatabase(candidate, databaseName, useConfiguredAuth ? configuredBuilder : null, out workingConn, out error))
                    {
                        _resolvedConnectionString = workingConn;
                        return _resolvedConnectionString;
                    }

                    attemptErrors.Add(candidate + ": " + error);
                }

                throw new InvalidOperationException(
                    "Không thể kết nối tới SQL Server hoặc LocalDB để khởi tạo CSDL '" + databaseName + "'.\n" +
                    "Các server đã thử:\n - " + string.Join("\n - ", attemptErrors));
            }
        }

        private static List<string> BuildCandidateServers(string configuredServer)
        {
            var list = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            AddCandidate(list, seen, configuredServer);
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

        private static bool TryEnsureDatabase(
            string serverName,
            string databaseName,
            SqlConnectionStringBuilder authSource,
            out string runtimeConnectionString,
            out string errorMessage)
        {
            runtimeConnectionString = null;
            errorMessage = null;

            bool isLocalDb = serverName.IndexOf("localdb", StringComparison.OrdinalIgnoreCase) >= 0;
            int timeout = isLocalDb ? 12 : 3;

            try
            {
                SqlConnectionStringBuilder masterBuilder = CreateBaseBuilder(serverName, "master", timeout, false, authSource);
                using (SqlConnection masterConn = new SqlConnection(masterBuilder.ConnectionString))
                {
                    masterConn.Open();
                    using (SqlCommand createDbCmd = masterConn.CreateCommand())
                    {
                        createDbCmd.CommandText = "IF DB_ID(@dbName) IS NULL BEGIN DECLARE @sql NVARCHAR(MAX) = N'CREATE DATABASE ' + QUOTENAME(@dbName); EXEC(@sql); END;";
                        createDbCmd.Parameters.AddWithValue("@dbName", databaseName);
                        createDbCmd.ExecuteNonQuery();
                    }
                }

                SqlConnectionStringBuilder setupDbBuilder = CreateBaseBuilder(serverName, databaseName, timeout, false, authSource);
                SqlConnection dbConn = OpenWithRetry(setupDbBuilder.ConnectionString, 4, 300);
                using (dbConn)
                {
                    using (SqlCommand schemaCmd = dbConn.CreateCommand())
                    {
                        schemaCmd.CommandText = SchemaAndSeedSql;
                        schemaCmd.ExecuteNonQuery();
                    }
                }

                SqlConnectionStringBuilder runtimeBuilder = CreateBaseBuilder(serverName, databaseName, 15, true, authSource);
                runtimeBuilder.MultipleActiveResultSets = true;
                runtimeBuilder.ApplicationName = "EntityFramework";
                runtimeConnectionString = runtimeBuilder.ConnectionString;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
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

        private static SqlConnectionStringBuilder CreateBaseBuilder(
            string serverName,
            string databaseName,
            int timeoutSeconds,
            bool pooling,
            SqlConnectionStringBuilder authSource)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = serverName,
                InitialCatalog = databaseName,
                TrustServerCertificate = true,
                ConnectTimeout = timeoutSeconds,
                Pooling = pooling
            };

            if (authSource != null && !authSource.IntegratedSecurity)
            {
                builder.IntegratedSecurity = false;
                builder.UserID = authSource.UserID;
                builder.Password = authSource.Password;
            }
            else
            {
                builder.IntegratedSecurity = true;
            }

            return builder;
        }
    }
}

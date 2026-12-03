using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace ToolXuatBaiDe03
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args != null && args.Length >= 3 && string.Equals(args[0], "--cli", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    string folderName = args[1];
                    string outputDir = args[2];
                    string sqlServer = null;
                    bool setupDb = true;

                    for (int i = 3; i < args.Length; i++)
                    {
                        if (string.Equals(args[i], "--no-db", StringComparison.OrdinalIgnoreCase))
                        {
                            setupDb = false;
                        }
                        else if (sqlServer == null)
                        {
                            sqlServer = args[i];
                        }
                    }

                    ExportResult res = ExportService.ExportSubmission(
                        folderName,
                        outputDir,
                        overwrite: true,
                        setupDatabase: setupDb,
                        preferredSqlServer: sqlServer,
                        reportProgress: msg => Console.WriteLine(msg));

                    Console.WriteLine("FOLDER=" + res.TargetDir);
                    Console.WriteLine("ZIP=" + res.TargetZip);
                    Console.WriteLine("SQL_SERVER=" + (res.SqlServerUsed ?? string.Empty));
                    Console.WriteLine("DB_READY=" + res.DatabaseReady);
                    Console.WriteLine("DB_MSG=" + res.DatabaseStatusMessage);
                    return 0;
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine("ERROR: " + ex.Message);
                    return 1;
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args != null && args.Length >= 2 && string.Equals(args[0], "--screenshot", StringComparison.OrdinalIgnoreCase))
            {
                using (var form = new frmExport())
                {
                    form.StartPosition = FormStartPosition.Manual;
                    form.Location = new Point(-2000, -2000);
                    form.ShowInTaskbar = false;
                    form.Show();
                    Application.DoEvents();

                    using (var bmp = new Bitmap(form.Width, form.Height))
                    {
                        form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                        bmp.Save(args[1], ImageFormat.Png);
                    }
                }
                return 0;
            }

            Application.Run(new frmExport());
            return 0;
        }
    }
}

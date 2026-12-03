using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToolXuatBaiDe03
{
    public sealed class frmExport : Form
    {
        private Label lblTitle;
        private Label lblFolderName;
        private TextBox txtFolderName;
        private Label lblOutputDir;
        private TextBox txtOutputDir;
        private Button btnBrowse;
        private Label lblSqlServer;
        private ComboBox cboSqlServer;
        private Button btnTestDb;
        private CheckBox chkSetupDb;
        private CheckBox chkOverwrite;
        private CheckBox chkOpenExplorer;
        private ProgressBar prgStatus;
        private Label lblStatus;
        private Button btnExport;
        private Button btnClose;
        private bool _isBusy;

        public frmExport()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblFolderName = new Label();
            txtFolderName = new TextBox();
            lblOutputDir = new Label();
            txtOutputDir = new TextBox();
            btnBrowse = new Button();
            lblSqlServer = new Label();
            cboSqlServer = new ComboBox();
            btnTestDb = new Button();
            chkSetupDb = new CheckBox();
            chkOverwrite = new CheckBox();
            chkOpenExplorer = new CheckBox();
            prgStatus = new ProgressBar();
            lblStatus = new Label();
            btnExport = new Button();
            btnClose = new Button();

            SuspendLayout();

            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.Location = new Point(16, 14);
            lblTitle.Size = new Size(508, 28);
            lblTitle.Text = "XUẤT THƯ MỤC & FILE ZIP BÀI THI (ĐỀ 03)";
            lblTitle.UseMnemonic = false;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblFolderName.AutoSize = true;
            lblFolderName.Location = new Point(18, 58);
            lblFolderName.Text = "Tên thư mục chính:";

            txtFolderName.Location = new Point(160, 54);
            txtFolderName.Size = new Size(360, 25);
            txtFolderName.Text = "HoangTrongTin_23000063";
            txtFolderName.TabIndex = 0;

            lblOutputDir.AutoSize = true;
            lblOutputDir.Location = new Point(18, 94);
            lblOutputDir.Text = "Thư mục lưu kết quả:";

            txtOutputDir.Location = new Point(160, 90);
            txtOutputDir.Size = new Size(276, 25);
            txtOutputDir.Text = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
            txtOutputDir.TabIndex = 1;

            btnBrowse.Location = new Point(442, 89);
            btnBrowse.Size = new Size(78, 27);
            btnBrowse.Text = "Chọn...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.TabIndex = 2;
            btnBrowse.Click += btnBrowse_Click;

            lblSqlServer.AutoSize = true;
            lblSqlServer.Location = new Point(18, 130);
            lblSqlServer.Text = "SQL Server:";

            cboSqlServer.DropDownStyle = ComboBoxStyle.DropDown;
            cboSqlServer.Location = new Point(160, 126);
            cboSqlServer.Size = new Size(262, 25);
            cboSqlServer.Items.Add(SqlServerHelper.AutoDetectLabel);
            cboSqlServer.Text = SqlServerHelper.AutoDetectLabel;
            cboSqlServer.TabIndex = 3;

            btnTestDb.Location = new Point(428, 125);
            btnTestDb.Size = new Size(92, 27);
            btnTestDb.Text = "Kiểm tra DB";
            btnTestDb.UseVisualStyleBackColor = true;
            btnTestDb.TabIndex = 4;
            btnTestDb.Click += btnTestDb_Click;

            chkSetupDb.AutoSize = true;
            chkSetupDb.Checked = true;
            chkSetupDb.CheckState = CheckState.Checked;
            chkSetupDb.Location = new Point(160, 160);
            chkSetupDb.UseMnemonic = false;
            chkSetupDb.Text = "Tự động tạo CSDL và cập nhật App.config";
            chkSetupDb.TabIndex = 5;

            chkOverwrite.AutoSize = true;
            chkOverwrite.Checked = true;
            chkOverwrite.CheckState = CheckState.Checked;
            chkOverwrite.Location = new Point(160, 186);
            chkOverwrite.Text = "Ghi đè nếu thư mục / file .zip đã tồn tại";
            chkOverwrite.TabIndex = 6;

            chkOpenExplorer.AutoSize = true;
            chkOpenExplorer.Checked = true;
            chkOpenExplorer.CheckState = CheckState.Checked;
            chkOpenExplorer.Location = new Point(160, 212);
            chkOpenExplorer.Text = "Mở thư mục chứa file .zip sau khi xuất";
            chkOpenExplorer.TabIndex = 7;

            prgStatus.Location = new Point(20, 244);
            prgStatus.Size = new Size(500, 14);
            prgStatus.Style = ProgressBarStyle.Blocks;

            lblStatus.Location = new Point(20, 263);
            lblStatus.Size = new Size(500, 32);
            lblStatus.ForeColor = Color.FromArgb(64, 64, 64);
            lblStatus.Text = "Sẵn sàng. Nhập tên thư mục và nhấn Enter để xuất bài.";

            btnExport.BackColor = Color.FromArgb(0, 120, 215);
            btnExport.ForeColor = Color.White;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnExport.Location = new Point(214, 304);
            btnExport.Size = new Size(216, 34);
            btnExport.Text = "Xuất Folder + ZIP (Enter)";
            btnExport.TabIndex = 8;
            btnExport.Click += btnExport_Click;

            btnClose.Location = new Point(438, 304);
            btnClose.Size = new Size(82, 34);
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.TabIndex = 9;
            btnClose.Click += btnClose_Click;

            AcceptButton = btnExport;
            CancelButton = btnClose;
            ClientSize = new Size(540, 355);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tool Xuất Bài Thi - Đề 003 (De03)";

            Controls.Add(lblTitle);
            Controls.Add(lblFolderName);
            Controls.Add(txtFolderName);
            Controls.Add(lblOutputDir);
            Controls.Add(txtOutputDir);
            Controls.Add(btnBrowse);
            Controls.Add(lblSqlServer);
            Controls.Add(cboSqlServer);
            Controls.Add(btnTestDb);
            Controls.Add(chkSetupDb);
            Controls.Add(chkOverwrite);
            Controls.Add(chkOpenExplorer);
            Controls.Add(prgStatus);
            Controls.Add(lblStatus);
            Controls.Add(btnExport);
            Controls.Add(btnClose);

            Shown += frmExport_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        private async void frmExport_Shown(object sender, EventArgs e)
        {
            txtFolderName.Focus();
            txtFolderName.SelectAll();

            try
            {
                List<string> discovered = await Task.Run(() => SqlServerHelper.ProbeAvailableServers());
                if (IsDisposed)
                {
                    return;
                }

                string currentText = cboSqlServer.Text;
                cboSqlServer.BeginUpdate();
                try
                {
                    cboSqlServer.Items.Clear();
                    cboSqlServer.Items.Add(SqlServerHelper.AutoDetectLabel);
                    foreach (string s in discovered)
                    {
                        cboSqlServer.Items.Add(s);
                    }

                    if (!string.IsNullOrWhiteSpace(currentText))
                    {
                        cboSqlServer.Text = currentText;
                    }
                    else
                    {
                        cboSqlServer.SelectedIndex = 0;
                    }
                }
                finally
                {
                    cboSqlServer.EndUpdate();
                }

                if (discovered.Count > 0 && !_isBusy)
                {
                    lblStatus.Text = "Phát hiện SQL khả dụng: " + string.Join(", ", discovered);
                }
            }
            catch
            {
                // Ignore background probe failures
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Chọn thư mục lưu bài thi xuất ra";
                if (Directory.Exists(txtOutputDir.Text))
                {
                    dlg.SelectedPath = txtOutputDir.Text;
                }

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    txtOutputDir.Text = dlg.SelectedPath;
                }
            }
        }

        private async void btnTestDb_Click(object sender, EventArgs e)
        {
            if (_isBusy)
            {
                return;
            }

            string preferredServer = cboSqlServer.Text;
            SetBusy(true);
            try
            {
                DatabaseSetupResult result = await Task.Run(() =>
                    SqlServerHelper.EnsureDatabaseReady(preferredServer, msg =>
                    {
                        if (!IsDisposed && IsHandleCreated)
                        {
                            BeginInvoke((Action)(() => lblStatus.Text = msg));
                        }
                    }));

                prgStatus.Style = ProgressBarStyle.Blocks;
                if (result.Success)
                {
                    prgStatus.Value = 100;
                    lblStatus.Text = result.Message;
                    if (!string.IsNullOrEmpty(result.ServerUsed) && !cboSqlServer.Items.Contains(result.ServerUsed))
                    {
                        cboSqlServer.Items.Add(result.ServerUsed);
                    }

                    MessageBox.Show(this, result.Message, "Kết nối CSDL thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    prgStatus.Value = 0;
                    lblStatus.Text = result.Message;
                    MessageBox.Show(this, result.Message, "Chưa kết nối được SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                prgStatus.Style = ProgressBarStyle.Blocks;
                prgStatus.Value = 0;
                lblStatus.Text = "Lỗi kiểm tra DB: " + ex.Message;
                MessageBox.Show(this, ex.Message, "Lỗi kiểm tra DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (!_isBusy)
            {
                Close();
            }
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if (_isBusy)
            {
                return;
            }

            string folderName = txtFolderName.Text;
            string outputDir = txtOutputDir.Text;
            bool overwrite = chkOverwrite.Checked;
            bool setupDb = chkSetupDb.Checked;
            string preferredSqlServer = cboSqlServer.Text;
            bool openExplorer = chkOpenExplorer.Checked;

            SetBusy(true);
            try
            {
                ExportResult result = await Task.Run(() =>
                    ExportService.ExportSubmission(
                        folderName,
                        outputDir,
                        overwrite,
                        setupDb,
                        preferredSqlServer,
                        msg =>
                        {
                            if (!IsDisposed && IsHandleCreated)
                            {
                                BeginInvoke((Action)(() => lblStatus.Text = msg));
                            }
                        }));

                prgStatus.Style = ProgressBarStyle.Blocks;
                prgStatus.Value = 100;
                lblStatus.Text = result.DatabaseReady
                    ? "Xuất bài thành công! CSDL sẵn sàng trên " + result.SqlServerUsed
                    : "Đã xuất bài (chưa kết nối được SQL Server).";

                if (openExplorer && File.Exists(result.TargetZip))
                {
                    Process.Start("explorer.exe", "/select,\"" + result.TargetZip + "\"");
                }

                string message = "Đã xuất bài thi thành công!\n\n" +
                                 "Thư mục: " + result.TargetDir + "\n" +
                                 "File ZIP: " + result.TargetZip + "\n" +
                                 "CSDL: " + result.DatabaseStatusMessage;

                MessageBoxIcon icon = (setupDb && !result.DatabaseReady) ? MessageBoxIcon.Warning : MessageBoxIcon.Information;
                string title = (setupDb && !result.DatabaseReady) ? "Hoàn tất (Cảnh báo CSDL)" : "Hoàn tất";
                MessageBox.Show(this, message, title, MessageBoxButtons.OK, icon);
            }
            catch (Exception ex)
            {
                prgStatus.Style = ProgressBarStyle.Blocks;
                prgStatus.Value = 0;
                lblStatus.Text = "Có lỗi xảy ra: " + ex.Message;
                MessageBox.Show(this, ex.Message, "Lỗi xuất bài", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
                txtFolderName.Focus();
            }
        }

        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            txtFolderName.Enabled = !busy;
            txtOutputDir.Enabled = !busy;
            btnBrowse.Enabled = !busy;
            cboSqlServer.Enabled = !busy;
            btnTestDb.Enabled = !busy;
            chkSetupDb.Enabled = !busy;
            chkOverwrite.Enabled = !busy;
            chkOpenExplorer.Enabled = !busy;
            btnExport.Enabled = !busy;
            btnClose.Enabled = !busy;
            prgStatus.Style = busy ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
            if (!busy && prgStatus.Value != 100)
            {
                prgStatus.Value = 0;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using De03.BLL;
using De03.Models;

namespace De03.GUI
{
    public partial class frmSach : Form
    {
        private readonly TheLoaiBLL _theLoaiBLL = new TheLoaiBLL();
        private readonly SachBLL _sachBLL = new SachBLL();

        private bool _isAdding;
        private bool _isEditing;
        private bool _isBinding;
        private bool _allowClose;

        public frmSach()
        {
            InitializeComponent();
            AssignButtonIcons();
        }

        private void AssignButtonIcons()
        {
            btnThem.Image = IconHelper.CreateAddIcon();
            btnSua.Image = IconHelper.CreateEditIcon();
            btnXoa.Image = IconHelper.CreateDeleteIcon();
            btnLuu.Image = IconHelper.CreateSaveIcon();
            btnHuy.Image = IconHelper.CreateCancelIcon();
            btnThoat.Image = IconHelper.CreateExitIcon();
            btnTimKiem.Image = IconHelper.CreateSearchIcon();
            btnTaiLai.Image = IconHelper.CreateReloadIcon();
        }

        private void frmSach_Load(object sender, EventArgs e)
        {
            try
            {
                LoadTheLoai(includeAll: true);
                SetInitialState();
                LoadSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTheLoai(bool includeAll)
        {
            var categories = _theLoaiBLL.GetAll();
            if (includeAll)
            {
                categories.Insert(0, new TheLoai
                {
                    MaTL = string.Empty,
                    TenTL = "-- Tất cả --"
                });
            }

            cboTheLoai.DataSource = null;
            cboTheLoai.DataSource = categories;
            cboTheLoai.DisplayMember = "TenTL";
            cboTheLoai.ValueMember = "MaTL";
            if (cboTheLoai.Items.Count > 0)
            {
                cboTheLoai.SelectedIndex = 0;
            }
        }

        private void LoadSach(List<SachDTO> data = null, string selectMaSach = null, bool syncInputs = true)
        {
            _isBinding = true;
            try
            {
                var list = data ?? _sachBLL.GetAll();
                dgvSach.AutoGenerateColumns = false;
                dgvSach.DataSource = null;
                dgvSach.DataSource = list;

                if (dgvSach.Rows.Count > 0)
                {
                    int targetRowIndex = 0;
                    if (!string.IsNullOrWhiteSpace(selectMaSach))
                    {
                        string key = selectMaSach.Trim();
                        for (int i = 0; i < dgvSach.Rows.Count; i++)
                        {
                            var item = dgvSach.Rows[i].DataBoundItem as SachDTO;
                            if (item != null && string.Equals(item.MaSach, key, StringComparison.OrdinalIgnoreCase))
                            {
                                targetRowIndex = i;
                                break;
                            }
                        }
                    }

                    dgvSach.ClearSelection();
                    dgvSach.Rows[targetRowIndex].Selected = true;
                    dgvSach.CurrentCell = dgvSach.Rows[targetRowIndex].Cells[0];
                }
            }
            finally
            {
                _isBinding = false;
            }

            if (syncInputs)
            {
                DisplaySelectedRow();
            }
        }

        private void SetInitialState()
        {
            _isAdding = false;
            _isEditing = false;

            txtMaSach.Enabled = false;
            txtTenSach.Enabled = false;
            dtNgayXuatBan.Enabled = false;
            cboTheLoai.Enabled = true;

            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;

            btnLuu.Enabled = false;
            btnHuy.Enabled = false;

            btnThoat.Enabled = true;
            btnTimKiem.Enabled = true;
            btnTaiLai.Enabled = true;
            dgvSach.Enabled = true;
        }

        private void SetEditState(bool isAdding)
        {
            txtMaSach.Enabled = isAdding;
            txtTenSach.Enabled = true;
            dtNgayXuatBan.Enabled = true;
            cboTheLoai.Enabled = true;

            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;

            btnLuu.Enabled = true;
            btnHuy.Enabled = true;

            btnTimKiem.Enabled = false;
            btnTaiLai.Enabled = false;
            dgvSach.Enabled = false;
        }

        private void ClearInputs()
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            dtNgayXuatBan.Value = DateTime.Today;
            if (cboTheLoai.Items.Count > 0)
            {
                cboTheLoai.SelectedIndex = 0;
            }
        }

        private void DisplaySelectedRow()
        {
            if (dgvSach.CurrentRow == null || dgvSach.CurrentRow.Index < 0)
            {
                ClearInputs();
                return;
            }

            var item = dgvSach.CurrentRow.DataBoundItem as SachDTO;
            if (item == null)
            {
                return;
            }

            txtMaSach.Text = item.MaSach?.Trim();
            txtTenSach.Text = item.TenSach;
            dtNgayXuatBan.Value = item.NgayXuatBan == DateTime.MinValue ? DateTime.Today : item.NgayXuatBan;

            if (!string.IsNullOrWhiteSpace(item.MaTL))
            {
                cboTheLoai.SelectedValue = item.MaTL.Trim();
            }
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !_isBinding && !_isAdding && !_isEditing)
            {
                DisplaySelectedRow();
            }
        }

        private void dgvSach_SelectionChanged(object sender, EventArgs e)
        {
            if (!_isBinding && !_isAdding && !_isEditing)
            {
                DisplaySelectedRow();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            _isEditing = false;

            LoadTheLoai(includeAll: false);
            ClearInputs();
            SetEditState(isAdding: true);
            txtMaSach.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSach.CurrentRow == null || !(dgvSach.CurrentRow.DataBoundItem is SachDTO selected))
            {
                MessageBox.Show("Vui lòng chọn sách cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isAdding = false;
            _isEditing = true;

            string currentMaTL = selected.MaTL?.Trim();
            LoadTheLoai(includeAll: false);

            txtMaSach.Text = selected.MaSach?.Trim();
            txtTenSach.Text = selected.TenSach;
            dtNgayXuatBan.Value = selected.NgayXuatBan;
            if (!string.IsNullOrEmpty(currentMaTL))
            {
                cboTheLoai.SelectedValue = currentMaTL;
            }

            SetEditState(isAdding: false);
            txtTenSach.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maSach = txtMaSach.Text.Trim();
            string tenSach = txtTenSach.Text.Trim();
            string maTL = cboTheLoai.SelectedValue?.ToString().Trim();

            if (string.IsNullOrEmpty(maSach))
            {
                MessageBox.Show("Vui lòng nhập Mã sách.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSach.Focus();
                return;
            }

            if (string.IsNullOrEmpty(tenSach))
            {
                MessageBox.Show("Vui lòng nhập Tên sách.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSach.Focus();
                return;
            }

            if (string.IsNullOrEmpty(maTL))
            {
                MessageBox.Show("Vui lòng chọn Thể loại.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTheLoai.Focus();
                return;
            }

            var sach = new Sach
            {
                MaSach = maSach,
                TenSach = tenSach,
                NgayXuatBan = dtNgayXuatBan.Value.Date,
                MaTL = maTL
            };

            try
            {
                if (_isAdding)
                {
                    _sachBLL.Add(sach);
                    MessageBox.Show("Thêm sách mới thành công.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (_isEditing)
                {
                    _sachBLL.Update(sach);
                    MessageBox.Show("Cập nhật thông tin sách thành công.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadTheLoai(includeAll: true);
                SetInitialState();
                LoadSach(selectMaSach: maSach);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi lưu dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LoadTheLoai(includeAll: true);
            SetInitialState();
            LoadSach();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSach.CurrentRow == null || !(dgvSach.CurrentRow.DataBoundItem is SachDTO selected))
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sách '{selected.TenSach}' (Mã: {selected.MaSach}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _sachBLL.Delete(selected.MaSach);
                LoadTheLoai(includeAll: true);
                SetInitialState();
                LoadSach();
                MessageBox.Show("Xóa sách thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sách: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string maTL = cboTheLoai.SelectedValue?.ToString().Trim() ?? string.Empty;
                var results = _sachBLL.FilterByTheLoai(maTL);

                bool keepAllSelected = string.IsNullOrEmpty(maTL);
                LoadSach(data: results, syncInputs: !keepAllSelected);

                if (keepAllSelected)
                {
                    cboTheLoai.SelectedValue = string.Empty;
                    if (dgvSach.CurrentRow?.DataBoundItem is SachDTO first)
                    {
                        txtMaSach.Text = first.MaSach?.Trim();
                        txtTenSach.Text = first.TenSach;
                        dtNgayXuatBan.Value = first.NgayXuatBan;
                    }
                }
                else if (results.Count == 0)
                {
                    txtMaSach.Clear();
                    txtTenSach.Clear();
                    MessageBox.Show("Không tìm thấy sách nào thuộc thể loại đã chọn.", "Kết quả tìm kiếm",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            try
            {
                LoadTheLoai(includeAll: true);
                SetInitialState();
                LoadSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lại dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát ứng dụng không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _allowClose = true;
                Close();
            }
        }

        private void frmSach_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_allowClose)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát ứng dụng không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
    }
}

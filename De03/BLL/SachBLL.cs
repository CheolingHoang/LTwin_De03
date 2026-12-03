using System;
using System.Collections.Generic;
using De03.DAL;
using De03.Models;

namespace De03.BLL
{
    public class SachBLL
    {
        private readonly SachDAL _sachDAL = new SachDAL();

        public List<SachDTO> GetAll()
        {
            return _sachDAL.GetAll();
        }

        public List<SachDTO> FilterByTheLoai(string maTL)
        {
            if (string.IsNullOrWhiteSpace(maTL))
            {
                return _sachDAL.GetAll();
            }

            return _sachDAL.GetByTheLoai(maTL.Trim());
        }

        public void Add(Sach sach)
        {
            NormalizeAndValidate(sach);

            if (_sachDAL.Exists(sach.MaSach))
            {
                throw new InvalidOperationException($"Mã sách '{sach.MaSach}' đã tồn tại trong hệ thống.");
            }

            _sachDAL.Add(sach);
        }

        public void Update(Sach sach)
        {
            NormalizeAndValidate(sach);

            if (!_sachDAL.Exists(sach.MaSach))
            {
                throw new InvalidOperationException($"Không tìm thấy sách có mã '{sach.MaSach}' để cập nhật.");
            }

            _sachDAL.Update(sach);
        }

        public void Delete(string maSach)
        {
            string key = (maSach ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("Vui lòng chọn sách cần xóa.");
            }

            if (!_sachDAL.Exists(key))
            {
                throw new InvalidOperationException($"Không tìm thấy sách có mã '{key}' để xóa.");
            }

            _sachDAL.Delete(key);
        }

        private static void NormalizeAndValidate(Sach sach)
        {
            if (sach == null)
            {
                throw new ArgumentNullException(nameof(sach));
            }

            sach.MaSach = (sach.MaSach ?? string.Empty).Trim();
            sach.TenSach = (sach.TenSach ?? string.Empty).Trim();
            sach.MaTL = (sach.MaTL ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(sach.MaSach))
            {
                throw new ArgumentException("Mã sách không được để trống.");
            }

            if (sach.MaSach.Length > 6)
            {
                throw new ArgumentException("Mã sách tối đa 6 ký tự.");
            }

            if (string.IsNullOrEmpty(sach.TenSach))
            {
                throw new ArgumentException("Tên sách không được để trống.");
            }

            if (sach.TenSach.Length > 30)
            {
                throw new ArgumentException("Tên sách tối đa 30 ký tự.");
            }

            if (string.IsNullOrEmpty(sach.MaTL))
            {
                throw new ArgumentException("Vui lòng chọn thể loại sách.");
            }
        }
    }
}

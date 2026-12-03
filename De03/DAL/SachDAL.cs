using System;
using System.Collections.Generic;
using System.Linq;
using De03.Models;

namespace De03.DAL
{
    public class SachDAL
    {
        public List<SachDTO> GetAll()
        {
            using (var db = new QLSachContext())
            {
                var query = from s in db.Saches.AsNoTracking()
                            orderby s.MaSach
                            select new SachDTO
                            {
                                MaSach = s.MaSach.Trim(),
                                TenSach = s.TenSach,
                                NgayXuatBan = s.NgayXuatBan,
                                MaTL = s.MaTL.Trim(),
                                TenTL = s.TheLoai.TenTL
                            };

                return query.ToList();
            }
        }

        public List<SachDTO> GetByTheLoai(string maTL)
        {
            string key = (maTL ?? string.Empty).Trim();
            using (var db = new QLSachContext())
            {
                var query = from s in db.Saches.AsNoTracking()
                            where s.MaTL.Trim() == key
                            orderby s.MaSach
                            select new SachDTO
                            {
                                MaSach = s.MaSach.Trim(),
                                TenSach = s.TenSach,
                                NgayXuatBan = s.NgayXuatBan,
                                MaTL = s.MaTL.Trim(),
                                TenTL = s.TheLoai.TenTL
                            };

                return query.ToList();
            }
        }

        public bool Exists(string maSach)
        {
            string key = (maSach ?? string.Empty).Trim();
            using (var db = new QLSachContext())
            {
                return db.Saches.Any(s => s.MaSach.Trim() == key);
            }
        }

        public void Add(Sach sach)
        {
            using (var db = new QLSachContext())
            {
                db.Saches.Add(sach);
                db.SaveChanges();
            }
        }

        public void Update(Sach sach)
        {
            string key = (sach.MaSach ?? string.Empty).Trim();
            using (var db = new QLSachContext())
            {
                var existing = db.Saches.FirstOrDefault(s => s.MaSach.Trim() == key);
                if (existing == null)
                {
                    throw new InvalidOperationException($"Không tìm thấy sách có mã '{key}'.");
                }

                existing.TenSach = sach.TenSach;
                existing.NgayXuatBan = sach.NgayXuatBan;
                existing.MaTL = sach.MaTL;
                db.SaveChanges();
            }
        }

        public void Delete(string maSach)
        {
            string key = (maSach ?? string.Empty).Trim();
            using (var db = new QLSachContext())
            {
                var existing = db.Saches.FirstOrDefault(s => s.MaSach.Trim() == key);
                if (existing == null)
                {
                    throw new InvalidOperationException($"Không tìm thấy sách có mã '{key}'.");
                }

                db.Saches.Remove(existing);
                db.SaveChanges();
            }
        }
    }
}

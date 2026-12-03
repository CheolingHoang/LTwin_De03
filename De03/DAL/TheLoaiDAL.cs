using System.Collections.Generic;
using System.Linq;
using De03.Models;

namespace De03.DAL
{
    public class TheLoaiDAL
    {
        public List<TheLoai> GetAll()
        {
            using (var db = new QLSachContext())
            {
                var list = db.TheLoais
                    .AsNoTracking()
                    .OrderBy(t => t.MaTL)
                    .ToList();

                foreach (var item in list)
                {
                    item.MaTL = item.MaTL?.Trim();
                    item.TenTL = item.TenTL?.Trim();
                }

                return list;
            }
        }
    }
}

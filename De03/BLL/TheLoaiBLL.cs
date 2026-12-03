using System.Collections.Generic;
using De03.DAL;
using De03.Models;

namespace De03.BLL
{
    public class TheLoaiBLL
    {
        private readonly TheLoaiDAL _theLoaiDAL = new TheLoaiDAL();

        public List<TheLoai> GetAll()
        {
            return _theLoaiDAL.GetAll();
        }
    }
}

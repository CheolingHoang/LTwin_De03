using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace De03.Models
{
    [Table("Sach")]
    public partial class Sach
    {
        [Key]
        [StringLength(6)]
        public string MaSach { get; set; }

        [Required]
        [StringLength(30)]
        public string TenSach { get; set; }

        public DateTime NgayXuatBan { get; set; }

        [Required]
        [StringLength(2)]
        public string MaTL { get; set; }

        public virtual TheLoai TheLoai { get; set; }
    }
}

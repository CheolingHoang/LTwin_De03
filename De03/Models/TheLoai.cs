using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace De03.Models
{
    [Table("TheLoai")]
    public partial class TheLoai
    {
        public TheLoai()
        {
            Saches = new HashSet<Sach>();
        }

        [Key]
        [StringLength(2)]
        public string MaTL { get; set; }

        [Required]
        [StringLength(30)]
        public string TenTL { get; set; }

        public virtual ICollection<Sach> Saches { get; set; }
    }
}

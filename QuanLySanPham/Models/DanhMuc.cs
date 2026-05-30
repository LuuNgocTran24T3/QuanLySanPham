using System.ComponentModel.DataAnnotations;

namespace QuanLySanPham.Models
{
    public class DanhMuc
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được bỏ trống")]
        [StringLength(100)]
        public string TenDanhMuc { get; set; }

        public virtual ICollection<SanPham>? lstSanPham { get; set; }
    }
}
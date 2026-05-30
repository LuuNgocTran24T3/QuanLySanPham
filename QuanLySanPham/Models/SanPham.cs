using QuanLySanPham.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySanPham.Models
{
    public class SanPham
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(200)]
        public string TenSanPham { get; set; }

        [Required(ErrorMessage = "Công dụng không được để trống")]
        [StringLength(500)]
        public string CongDung { get; set; }

        [Required(ErrorMessage = "Giá không được để trống")]
        [Range(1, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Gia { get; set; }

        [Required(ErrorMessage = "Ngày sản xuất không được bỏ trống")]
        public DateTime NgaySanXuat { get; set; }

        [Required(ErrorMessage = "Hạn sử dụng không được bỏ trống")]
        public DateTime HanSuDung { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn trạng thái")]
        public TrangThaiSanPham TrangThaiSanPham { get; set; }

        [Display(Name = "Danh mục")]
        public int DanhMucId { get; set; }

        [ForeignKey("DanhMucId")]
        public virtual DanhMuc? objDanhMuc { get; set; }
    }
}
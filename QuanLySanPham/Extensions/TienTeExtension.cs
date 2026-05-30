namespace QuanLySanPham.Extensions
{
    public static class TienTeExtension
    {
        public static string ToCurrencyVN(this decimal decSoTien)
        {
            return string.Format("{0:N0} VNĐ", decSoTien);
        }
    }
}
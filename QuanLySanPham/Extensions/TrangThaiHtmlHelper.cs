using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLySanPham.Enums;

namespace QuanLySanPham.Extensions
{
    public static class TrangThaiHtmlHelper
    {
        public static IHtmlContent RenderTrangThai(
            this IHtmlHelper html,
            TrangThaiSanPham enumTrangThai)
        {
            string strHtml = "";

            switch (enumTrangThai)
            {
                case TrangThaiSanPham.ConHang:
                    strHtml =
                        "<span class='badge bg-success'>Còn hàng</span>";
                    break;

                case TrangThaiSanPham.HetHang:
                    strHtml =
                        "<span class='badge bg-danger'>Hết hàng</span>";
                    break;

                case TrangThaiSanPham.NgungBan:
                    strHtml =
                        "<span class='badge bg-secondary'>Ngừng bán</span>";
                    break;
            }

            return new HtmlString(strHtml);
        }
    }
}
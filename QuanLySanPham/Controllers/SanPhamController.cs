using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLySanPham.Data;
using QuanLySanPham.Enums;
using QuanLySanPham.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLySanPham.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly AppDbContext _context;

        public SanPhamController(AppDbContext context)
        {
            _context = context;
        }

        // GET: SanPham
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.SanPham.Include(s => s.objDanhMuc);
            return View(await appDbContext.ToListAsync());
        }

        // GET: SanPham/Details/5
        public async Task<IActionResult> Index(string strTenSanPham, string strCongDung, int? intDanhMucId, decimal? decGiaMin, decimal? decGiaMax, bool blGanHetHan = false)
        {
            var lstSanPham = _context.SanPham
                .Include(s => s.objDanhMuc)
                .AsQueryable();

            if (!string.IsNullOrEmpty(strTenSanPham))
            {
                lstSanPham = lstSanPham.Where(x =>
                    x.TenSanPham.Contains(strTenSanPham));
            }

            if (!string.IsNullOrEmpty(strCongDung))
            {
                lstSanPham = lstSanPham.Where(x =>
                    x.CongDung.Contains(strCongDung));
            }

            if (intDanhMucId.HasValue)
            {
                lstSanPham = lstSanPham.Where(x =>
                    x.DanhMucId == intDanhMucId);
            }

            if (decGiaMin.HasValue)
            {
                lstSanPham = lstSanPham.Where(x =>
                    x.Gia >= decGiaMin);
            }

            if (decGiaMax.HasValue)
            {
                lstSanPham = lstSanPham.Where(x =>
                    x.Gia <= decGiaMax);
            }

            if (blGanHetHan)
            {
                DateTime dtSau6Thang = DateTime.Now.AddMonths(6);

                lstSanPham = lstSanPham.Where(x =>
                    x.HanSuDung <= dtSau6Thang);
            }

            ViewBag.lstDanhMuc = _context.DanhMuc.ToList();

            return View(await lstSanPham.ToListAsync());
        }

        // GET: SanPham/Create
        public IActionResult Create()
        {
            ViewBag.TrangThaiList = Enum.GetValues(
                typeof(TrangThaiSanPham));

            return View();
        }

        // POST: SanPham/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TenSanPham,CongDung,Gia,NgaySanXuat,HanSuDung,TrangThaiSanPham,DanhMucId")] SanPham sanPham)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sanPham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DanhMucId"] = new SelectList(_context.DanhMuc, "Id", "TenDanhMuc", sanPham.DanhMucId);
            return View(sanPham);
        }

        // GET: SanPham/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sanPham = await _context.SanPham.FindAsync(id);
            if (sanPham == null)
            {
                return NotFound();
            }
            ViewData["DanhMucId"] = new SelectList(_context.DanhMuc, "Id", "TenDanhMuc", sanPham.DanhMucId);
            return View(sanPham);
        }

        // POST: SanPham/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TenSanPham,CongDung,Gia,NgaySanXuat,HanSuDung,TrangThaiSanPham,DanhMucId")] SanPham sanPham)
        {
            if (id != sanPham.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sanPham);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SanPhamExists(sanPham.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DanhMucId"] = new SelectList(_context.DanhMuc, "Id", "TenDanhMuc", sanPham.DanhMucId);
            return View(sanPham);
        }

        // GET: SanPham/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sanPham = await _context.SanPham
                .Include(s => s.objDanhMuc)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sanPham == null)
            {
                return NotFound();
            }

            return View(sanPham);
        }

        // POST: SanPham/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sanPham = await _context.SanPham.FindAsync(id);
            if (sanPham != null)
            {
                _context.SanPham.Remove(sanPham);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SanPhamExists(int id)
        {
            return _context.SanPham.Any(e => e.Id == id);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    public class SachOnlineController : Controller
    {

        SachOnlineEntities _data = new SachOnlineEntities();

        private List<SACH> LaySachMoi(int count)
        {
            return _data.SACHes.OrderByDescending(a => a.NgayCapNhat).Take(count).ToList();
        }

        private List<SACH> LaySachBanNhieu(int count)
        {
            // Sort by SoLuongBan (Sold Number) descending and take the top 6
            return _data.SACHes.OrderByDescending(s => s.SoLuongBan).Take(count).ToList();
        }

        public ActionResult ChuDePartial()
        {
            var listChuDe = from cd in _data.CHUDEs select cd;
            return PartialView(listChuDe);
        }

        // GET: SachOnline
        public ActionResult Index()
        {
            var listSachMoi = LaySachMoi(6); // Lấy 6 quyển sách mới nhất
            return View(listSachMoi);
        }

        public ActionResult NavPartial()
        {
            return PartialView();
        }

        public ActionResult SliderPartial()
        {
            return PartialView();
        }

        public ActionResult NhaXuatBanPartial()
        {
            var listNhaXuatBan = from nxb in _data.NHAXUATBANs select nxb;
            return PartialView(listNhaXuatBan);
        }

        public ActionResult SachBanNhieuPartial()
        {
            var sachBanNhieu = LaySachBanNhieu(6);
            return PartialView(sachBanNhieu);
        }

        public ActionResult SachTheoChuDe(int id)
        {
            var kq = (from s in _data.SACHes where s.MaCD == id select s).ToList();
            return View(kq);
        }
        
        public ActionResult SachTheoNhaXuatBan(int id)
        {
            var kq = (from s in _data.SACHes where s.MaNXB == id select s).ToList();
            return View(kq);
        }

        public ActionResult ChiTietSach(int id)
        {
            var sach = from s in _data.SACHes where s.MaSach == id select s;
            return View(sach.Single());
        }

        [HttpGet]
        public ActionResult DangKy()
        {
            return View("~/Views/User/DangKy.cshtml");
        }

        public ActionResult FooterPartial()
        {
            return PartialView();
        }
    }
}

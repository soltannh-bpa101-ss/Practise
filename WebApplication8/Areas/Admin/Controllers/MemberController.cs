using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using WebApplication8.DAL;
using WebApplication8.Models;
using WebApplication8.Utilities.Image;

namespace WebApplication8.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MemberController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _context;

        public MemberController(AppDbContext context ,IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            List<Member> members = _context.Members
                .Include(m => m.Position)
                .ToList();
            return View(members);
        }

        public IActionResult Add()
        {
            ViewBag.Positions = _context.Positions.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Add(Member member)
        {
            if (!member.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View();
            }
            if (!(member.ImageFile.Length < 2 * 1024 * 1024))
            {
                ModelState.AddModelError("ImageFile", "Image file must be maximum 2MB");
                return View();
            }
            member.ImageUrl = member.ImageFile.SaveImage("uploads/members", _env);

            if (!ModelState.IsValid) return View();
            _context.Members.Add(member);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
            
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Member member = _context.Members.Find(id);
            member.IsDeleted = true;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Restore(int id)
        {
            Member member = _context.Members.Find(id);
            member.IsDeleted = false;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

       
        
        public IActionResult Update(int id)
        {
            ViewBag.Positions = _context.Positions.ToList();
            Member member = _context.Members.Find(id);
            return View(member);
        }

        
        [HttpPost]
        public IActionResult Update(Member member)
        {
            Member oldMember = _context.Members.Find(member.Id);
            oldMember.Name = member.Name;
            oldMember.Surname = member.Surname;
            oldMember.PositionId = member.PositionId;
            oldMember.ImageUrl = member.ImageUrl;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}

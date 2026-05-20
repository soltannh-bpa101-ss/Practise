using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Core.Types;
using WebApplication8.DAL;
using WebApplication8.Models;

namespace WebApplication8.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PositionController : Controller
    {
        
        private readonly AppDbContext _context;
        public PositionController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Position> positions= _context.Positions.ToList();
            return View(positions);
        }

        public IActionResult Add()
        {
            return View();
        }

        [ HttpPost]
        public IActionResult Add(Position position)
        {
            ModelState.Remove("Members");
            if (!ModelState.IsValid)
            {
                return View(position);

            }
            _context.Positions.Add(position);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Position position = _context.Positions.Find(id);
            position.IsDeleted = true;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Restore(int id)
        {
            Position position = _context.Positions.Find(id);
            position.IsDeleted = false;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }



        public IActionResult Update(int id)
        {
            ViewBag.Positions = _context.Positions.ToList();
            Position position = _context.Positions.Find(id);
            return View(position);
        }


        [HttpPost]
        public IActionResult Update(Position position)
        {
            Position oldPosition = _context.Positions.Find(position.Id);
            oldPosition.Name = position.Name;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}

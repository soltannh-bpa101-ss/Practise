using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.CodeDom;
using System.Diagnostics;
using WebApplication8.DAL;
using WebApplication8.Models;

namespace WebApplication8.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Member> members = _context.Members
            .Include(m => m.Position) 
            .Where(m => !m.IsDeleted)
            .ToList();
            return View(members);
        }
        
       
    }
}

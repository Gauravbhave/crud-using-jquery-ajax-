using jquery_ajax_crud.Data;
using Microsoft.AspNetCore.Mvc;

namespace jquery_ajax_crud.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _dbcontext;
        public StudentController(AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }


        public IActionResult Index()
        {
            ViewBag.allcountry = _dbcontext.Mycountries.ToList();
            return View();
        }
    }
}

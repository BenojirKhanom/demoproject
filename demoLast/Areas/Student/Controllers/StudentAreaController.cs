using Microsoft.AspNetCore.Mvc;

namespace demoLast.Areas.Student.Controllers
{
    [Area("Student")]
    public class StudentAreaController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }
    }
}

using demoLast.Data;
using demoLast.Models;
using demoLast.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace demoLast.Controllers
{
    public class StudentInfoNewController : Controller
    {
        private readonly Appdbcontex _context;
        private readonly IStudentInfoService _studentInfoService;
        public StudentInfoNewController(Appdbcontex contex ,
            IStudentInfoService studentInfoService)
        {
            _context = contex;
            _studentInfoService= studentInfoService;


        }

        [HttpGet]
        public async Task<IActionResult> Index(int? id)
        {
            var vm = new StudentViewModel
            {
                //Students = await _context.Students.ToListAsync()
                Students = await _studentInfoService.GetAllStudents()
            };

            // EDIT
            if (id != null)
            {
                var student = await _context.Students.FindAsync(id);

                if (student != null)
                {
                    vm.Id = student.Id;
                    vm.Name = student.Name;
                    vm.Age = student.Age;
                    vm.Email = student.Email;
                    vm.DateOfBirth = student.DateOfBirth;
                }
            }

            return View(vm);
        }


        [HttpPost]
        public IActionResult Index(int id)
        {
            return View();
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            return View();
        }
    }
}

using demoLast.Data;
using demoLast.Models;
using demoLast.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace demoLast.Controllers
{
    //[AllowAnonymous]
    // [Authorize]
    [Area("Admin")]
    public class StudentInfoController : Controller
    {
        private readonly IStudentInfoService _studentInfoService;
        public StudentInfoController(IStudentInfoService studentInfoService)
        {
            _studentInfoService = studentInfoService;

        }

        // LIST + EDIT
       // [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(int? id)
        {
            var vm = new StudentViewModel
            {
                
                Students = await _studentInfoService.GetAllStudents()
            };

            // EDIT
            if (id != null)
            {
               
                var student = await _studentInfoService.GetStudentByIdAsync((int)id);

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

        // SAVE + UPDATE
        [HttpPost]
        public async Task<IActionResult> Index(StudentViewModel vm)
        {
            if (!ModelState.IsValid)
            {
              
                vm.Students = await _studentInfoService.GetAllStudents();
                return View(vm);
            }

            var student = new Student
            {
                Id = vm.Id,
                Name = vm.Name,
                Age = vm.Age,
                Email = vm.Email,
                DateOfBirth = vm.DateOfBirth
            };
            var stdId = await _studentInfoService.SaveStudentAsync(student); 
           
            #region


            // UPDATE
            //if (vm.Id > 0)
            //{
            //    var student = await _studentInfoService.GetStudentByIdAsync(vm.Id);

            //    if (student != null)
            //    {
            //        student.Name = vm.Name;
            //        student.Age = vm.Age;
            //        student.Email = vm.Email;
            //        student.DateOfBirth = vm.DateOfBirth;
            //    }
            //}
            //else
            //{
            //    // SAVE
            //    var student = new Student
            //    {
            //        Id=0,
            //        Name = vm.Name,
            //        Age = vm.Age,
            //        Email = vm.Email,
            //        DateOfBirth = vm.DateOfBirth
            //    };

            //    _context.Students.Add(student);
            //}

            //await _context.SaveChangesAsync();
            #endregion
            return RedirectToAction("Index");
        }

        // DELETE
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _studentInfoService.DeleteStudentAsync(id);
            return RedirectToAction("Index");
        }
    }
}

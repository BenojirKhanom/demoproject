using demoLast.Data;
using Microsoft.EntityFrameworkCore;

namespace demoLast.Services
{
    public class StudentServices : IStudentServices
    {
        private readonly Appdbcontex _context;

        public StudentServices(Appdbcontex context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            var data = await _context.Students.ToListAsync();
            return data;
        }
        public async Task<Student> GetStudentByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }
    }
}

using demoLast.Data;
using Microsoft.EntityFrameworkCore;

namespace demoLast.Services
{
    public class StudentInfoService : IStudentInfoService
    {
        private readonly Appdbcontex _context;
        public StudentInfoService(Appdbcontex context)
        {
            _context = context;
        }

        //public async Task<IEnumerable<Student>> GetAllStudents()
        //{
        //    try
        //    {
        //         var data = await _context.Students.ToListAsync();
        //         return data;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
           
        //}

        public async Task<IEnumerable<Student>> GetAllStudents()
        {
            try
            {
                var data = await _context.Students.ToListAsync();
                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);

                throw;
            }
            finally
            {
                Console.WriteLine("GetAllStudents method execution completed.");
            }
        }


        public async Task<Student> GetStudentByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }


        // Save student (Add or Update)
        public async Task<int> SaveStudentAsync(Student student)
        {
            if (student.Id == 0)
            {
                // Add new student
                await _context.Students.AddAsync(student);
            }
            else
            {
                // Update existing student
                _context.Students.Update(student);
            }

            await _context.SaveChangesAsync();
            return student.Id;
        }

        public async Task<int> DeleteStudentAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();

                return student.Id;
            }

            return 0;
        }

    }
}

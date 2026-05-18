using demoLast.Data;

namespace demoLast.Services
{
    public interface IStudentInfoService
    {
        Task<IEnumerable<Student>> GetAllStudents();
        Task<Student> GetStudentByIdAsync(int id);
        Task<int> SaveStudentAsync(Student student);
        Task<int> DeleteStudentAsync(int id);
    }
}

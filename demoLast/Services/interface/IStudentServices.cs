using demoLast.Data;

namespace demoLast.Services
{
    public interface IStudentServices
    {
        Task<Student> GetStudentByIdAsync(int id);
        Task<IEnumerable<Student>> GetAllStudentsAsync();
    }
}

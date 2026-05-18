using demoLast.Data;
using System.ComponentModel.DataAnnotations;

namespace demoLast.Models
{
    public class StudentViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string? Email { get; set; }

        public DateTime DateOfBirth { get; set; }
        public IEnumerable<Student>? Students { get; set; }
    }
}

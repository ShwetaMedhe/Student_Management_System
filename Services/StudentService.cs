using StudentAPI.Models;
using StudentAPI.Repository;
namespace StudentAPI.Services;
public class StudentService
{
    private readonly IStudentRepository _repo;

    public StudentService(IStudentRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<Student>> GetStudents() => await _repo.GetAll();
    public async Task<Student> GetStudent(int id) => await _repo.GetById(id);
    public async Task AddStudent(Student s) => await _repo.Add(s);
    public async Task UpdateStudent(Student s) => await _repo.Update(s);
    public async Task DeleteStudent(int id) => await _repo.Delete(id);
}
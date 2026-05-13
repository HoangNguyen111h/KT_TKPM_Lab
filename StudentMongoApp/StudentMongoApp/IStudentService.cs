namespace StudentMongoApp
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllAsync();

        Task AddAsync(Student student);

        Task DeleteAsync(int id);

        Task UpdateAsync(Student student);

        Task<List<Student>> SearchAsync(string keyword);
    }
}
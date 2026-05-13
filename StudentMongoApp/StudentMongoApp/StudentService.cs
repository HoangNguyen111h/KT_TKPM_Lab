namespace StudentMongoApp
{
    public class StudentService : IStudentService
    {
        private readonly StudentRepository repository;

        public StudentService(StudentRepository repository)
        {
            this.repository = repository;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await repository.GetAllAsync();
        }

        public async Task AddAsync(Student student)
        {
            await repository.AddAsync(student);
        }

        public async Task DeleteAsync(int id)
        {
            await repository.DeleteAsync(id);
        }

        public async Task UpdateAsync(Student student)
        {
            await repository.UpdateAsync(student);
        }

        public async Task<List<Student>> SearchAsync(string keyword)
        {
            return await repository.SearchAsync(keyword);
        }
    }
}
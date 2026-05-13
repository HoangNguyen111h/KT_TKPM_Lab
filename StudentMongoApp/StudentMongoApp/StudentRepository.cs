using MongoDB.Driver;

namespace StudentMongoApp
{
    public class StudentRepository
    {
        private readonly IMongoCollection<Student> students;

        private int nextId = 1;

        public StudentRepository()
        {
            var client = new MongoClient(
                "mongodb://localhost:27017"
            );

            var database = client.GetDatabase("StudentDB");

            students = database.GetCollection<Student>("Students");

            LoadNextId().Wait();
        }

        // Load ID tiếp theo
        private async Task LoadNextId()
        {
            var allStudents = await students
                .Find(_ => true)
                .ToListAsync();

            if (allStudents.Count > 0)
            {
                nextId = allStudents.Max(s => s.Id) + 1;
            }
        }

        // Lấy tất cả sinh viên
        public async Task<List<Student>> GetAllAsync()
        {
            return await students
                .Find(_ => true)
                .ToListAsync();
        }

        // Thêm sinh viên
        public async Task AddAsync(Student student)
        {
            student.Id = nextId++;

            await students.InsertOneAsync(student);
        }

        // Xóa sinh viên
        public async Task DeleteAsync(int id)
        {
            await students.DeleteOneAsync(s => s.Id == id);
        }

        // Sửa sinh viên
        public async Task UpdateAsync(Student student)
        {
            await students.ReplaceOneAsync(
                s => s.Id == student.Id,
                student
            );
        }

        // Tìm kiếm
        public async Task<List<Student>> SearchAsync(string keyword)
        {
            keyword = keyword.ToLower();

            return await students
                .Find(s =>
                    s.Id.ToString().Contains(keyword) ||
                    s.Name.ToLower().Contains(keyword) ||
                    s.Address.ToLower().Contains(keyword) ||
                    s.Grade.ToLower().Contains(keyword)
                )
                .ToListAsync();
        }
    }
}
namespace StudentMongoApp
{
    public class StudentUI
    {
        private readonly StudentService service;

        public StudentUI(StudentService service)
        {
            this.service = service;
        }

        public async Task Run()
        {
            while (true)
            {
                Console.Clear();

                await ShowStudents();

                ShowMenu();

                Console.Write("\nChọn: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await AddStudent();
                        break;

                    case "2":
                        await EditStudent();
                        break;

                    case "3":
                        await DeleteStudent();
                        break;

                    case "4":
                        await SearchStudent();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }

                Console.WriteLine("\nNhấn Enter để tiếp tục...");
                Console.ReadLine();
            }
        }

        private async Task ShowStudents()
        {
            var students = await service.GetAllAsync();

            Console.WriteLine("===== DANH SÁCH SINH VIÊN =====\n");

            foreach (var student in students)
            {
                Console.WriteLine(student);
            }

            if (students.Count == 0)
            {
                Console.WriteLine("Chưa có sinh viên nào.");
            }
        }

        private void ShowMenu()
        {
            Console.WriteLine("\n===== MENU =====");

            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Sửa sinh viên");
            Console.WriteLine("3. Xóa sinh viên");
            Console.WriteLine("4. Tìm kiếm sinh viên");
            Console.WriteLine("0. Thoát");
        }

        private async Task AddStudent()
        {
            Student student = new();

            Console.Write("Tên: ");
            student.Name = Console.ReadLine();

            Console.Write("Email: ");
            student.Email = Console.ReadLine();

            Console.Write("Địa chỉ: ");
            student.Address = Console.ReadLine();

            Console.Write("Tuổi: ");

            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                Console.WriteLine("Tuổi không hợp lệ!");
                return;
            }

            student.Age = age;

            Console.Write("Lớp: ");
            student.Grade = Console.ReadLine();

            await service.AddAsync(student);

            Console.WriteLine("Thêm sinh viên thành công!");
        }

        private async Task EditStudent()
        {
            Student student = new();

            Console.Write("Nhập ID cần sửa: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID không hợp lệ!");
                return;
            }

            student.Id = id;

            Console.Write("Tên mới: ");
            student.Name = Console.ReadLine();

            Console.Write("Email mới: ");
            student.Email = Console.ReadLine();

            Console.Write("Địa chỉ mới: ");
            student.Address = Console.ReadLine();

            Console.Write("Tuổi mới: ");

            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                Console.WriteLine("Tuổi không hợp lệ!");
                return;
            }

            student.Age = age;

            Console.Write("Lớp mới: ");
            student.Grade = Console.ReadLine();

            await service.UpdateAsync(student);

            Console.WriteLine("Cập nhật thành công!");
        }

        private async Task DeleteStudent()
        {
            Console.Write("Nhập ID cần xóa: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID không hợp lệ!");
                return;
            }

            await service.DeleteAsync(id);

            Console.WriteLine("Xóa thành công!");
        }

        private async Task SearchStudent()
        {
            Console.Write("Nhập từ khóa tìm kiếm: ");

            string keyword = Console.ReadLine();

            var results = await service.SearchAsync(keyword);

            Console.WriteLine("\n===== KẾT QUẢ =====\n");

            foreach (var student in results)
            {
                Console.WriteLine(student);
            }

            if (results.Count == 0)
            {
                Console.WriteLine("Không tìm thấy sinh viên.");
            }
        }
    }
}
using System.Text;
using StudentMongoApp;

Console.OutputEncoding = Encoding.UTF8;

Console.InputEncoding = Encoding.UTF8;

var repository = new StudentRepository();

var service = new StudentService(repository);

var ui = new StudentUI(service);

await ui.Run();
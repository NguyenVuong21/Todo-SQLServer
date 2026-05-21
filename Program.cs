using System.Text;
using Todo;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
if (File.Exists("todos.txt")) File.Delete("todos.txt");
new TodoUI().Run();
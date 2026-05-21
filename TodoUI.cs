using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo
{
    public class TodoUI
    {
        private readonly TodoService _service = new();

        public void ShowTodos()
        {
            Console.WriteLine("==== DANH SÁCH CÔNG VIỆC ====");
            var list = _service.GetAllTodo();
            if (list.Count == 0)
            {
                Console.WriteLine("(Chưa có công việc nào trong danh sách)");
            }
            else
            {
                foreach (var item in list)
                {
                    Console.WriteLine(item.ToString());
                }
            }
            Console.WriteLine("=============================");
        }

        public void ShowMenu()
        {
            Console.WriteLine("1. Thêm mới công việc");
            Console.WriteLine("2. Đánh dấu công việc");
            Console.WriteLine("3. Sửa công việc");
            Console.WriteLine("4. Xoá công việc");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn: ");
        }

        public void Add()
        {
            Console.Write("Nhập nội dung công việc: ");
            string input = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(input))
            {
                _service.AddTodo(input);
            }
            else
            {
                Console.WriteLine("Nội dung không được để trống! Nhấn phím bất kỳ để tiếp tục...");
                Console.ReadKey();
            }
        }

        public void Delete()
        {
            Console.Write("Nhập Id muốn xoá: ");
            // Thay thế int.Parse bằng int.TryParse để chống crash ứng dụng
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                _service.RemoveTodo(id);
            }
            else
            {
                Console.WriteLine("Id không hợp lệ (Phải là một số nguyên)! Nhấn phím bất kỳ để tiếp tục...");
                Console.ReadKey();
            }
        }

        public void Toggle()
        {
            Console.Write("Nhập Id muốn đánh dấu: ");
            // Thay thế int.Parse bằng int.TryParse để chống crash ứng dụng
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                _service.ToggleTodo(id);
            }
            else
            {
                Console.WriteLine("Id không hợp lệ (Phải là một số nguyên)! Nhấn phím bất kỳ để tiếp tục...");
                Console.ReadKey();
            }
        }

        public void Update()
        {
            Console.Write("Nhập Id muốn sửa: ");
            // Thay thế int.Parse bằng int.TryParse để chống crash ứng dụng
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Console.Write("Nhập nội dung mới: ");
                string title = Console.ReadLine() ?? "";
                _service.UpdateTodo(id, title);
            }
            else
            {
                Console.WriteLine("Id không hợp lệ (Phải là một số nguyên)! Nhấn phím bất kỳ để tiếp tục...");
                Console.ReadKey();
            }
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                ShowTodos();
                ShowMenu();
                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1":
                        Add(); break;
                    case "2":
                        Toggle(); break;
                    case "3":
                        Update(); break;
                    case "4":
                        Delete(); break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ! Nhấn phím bất kỳ để chọn lại...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
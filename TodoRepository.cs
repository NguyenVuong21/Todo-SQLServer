using System;
using System.Collections.Generic;
using System.Linq;

namespace Todo
{
    public class TodoRepository
    {
        // 1. Khai báo cầu nối DbContext tới SQL Server thay vì dùng List và file .txt
        private readonly AppDbContext _context = new();

        public TodoRepository()
        {
            // Tự động kiểm tra và đảm bảo Database/Bảng đã được khởi tạo
            _context.Database.EnsureCreated();
        }

        // 2. Lấy toàn bộ danh sách từ SQL Server lên
        public List<Todo> GetAll() => _context.Todos.ToList();

        // 3. Thêm mới một công việc vào SQL Server (Id tự tăng hệ thống tự lo)
        public Todo Add(string title)
        {
            var todo = new Todo()
            {
                Title = title,
                IsSuccess = false
            };
            _context.Todos.Add(todo);
            _context.SaveChanges(); // Lệnh đẩy dữ liệu xuống database
            return todo;
        }

        // 4. Xóa công việc khỏi SQL Server theo Id
        public bool Delete(int id)
        {
            var todo = _context.Todos.FirstOrDefault(x => x.Id == id);
            if (todo != null)
            {
                _context.Todos.Remove(todo);
                _context.SaveChanges(); // Xác nhận xóa xuống database
                return true;
            }
            return false;
        }

        // 5. Cập nhật nội dung công việc trong SQL Server
        public bool Update(int id, string title)
        {
            var todo = _context.Todos.FirstOrDefault(x => x.Id == id);
            if (todo != null)
            {
                todo.Title = title;
                _context.SaveChanges(); // Xác nhận lưu chỉnh sửa
                return true;
            }
            return false;
        }

        // 6. Thay đổi trạng thái hoàn thành (Toggle)
        public bool Toggle(int id)
        {
            var todo = _context.Todos.FirstOrDefault(x => x.Id == id);
            if (todo != null)
            {
                todo.IsSuccess = !todo.IsSuccess;
                _context.SaveChanges(); // Xác nhận cập nhật trạng thái
                return true;
            }
            return false;
        }
    }
}
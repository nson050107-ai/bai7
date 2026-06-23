using Microsoft.AspNetCore.Mvc;
using Mini_Project.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mini_Project.Controllers
{
    public class BookController : Controller
    {
        // Danh sách giả để lưu trữ dữ liệu tạm thời
        static List<Book> books = new List<Book>()
        {
            new Book { Id = 1, Name = "Clean Code", Price = 20 },
            new Book { Id = 2, Name = "ASP.NET MVC", Price = 15 },
            new Book { Id = 3, Name = "Design Pattern", Price = 25 }
        };

        // =========================
        // 1. Danh sách sách
        // ===================================
        public IActionResult Index()
        {
            return View(books);
        }

        // ===================================
        // 2. Chi tiết sách
        // ===================================
        public IActionResult Detail(int id)
        {
            // SỬA Ở ĐÂY: Thay '_context.Books' bằng danh sách giả 'books' ở trên
            var book = books.FirstOrDefault(b => b.Id == id);

            // 2. NẾU KHÔNG TÌM THẤY (book bị null ví dụ Id = 9) -> Trả về trang 404
            if (book == null)
            {
                return NotFound();
            }

            // 3. Nếu tìm thấy thì mới hiển thị giao diện
            return View(book);
        }

        // ===================================
        // 3. GET: Create
        // ===================================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // ===================================
        // 4. POST: Create
        // ===================================
        [HttpPost]
        public IActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                books.Add(book);
                ViewBag.Message = "Add book success";
            }

            return View(book);
        }
    }
}
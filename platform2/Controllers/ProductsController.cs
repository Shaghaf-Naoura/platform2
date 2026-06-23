using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using platform2.Models; // لكي يقرأ جداول الـ Models الخاصة بك

namespace platform2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        // حقن الـ DbContext الخاص بمشروعك (AppDbContext)
        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. جلب كل الكورسات من السيرفر (GET: api/products)
        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            // تأكد أن "Courses" هو اسم جدول الكورسات داخل ملف AppDbContext
            var courses = await _context.Courses.ToListAsync();
            return Ok(courses);
        }

        // 2. جلب كورس واحد محدد عن طريق الـ ID (GET: api/products/5)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound(new { message = "الكورس غير موجود!" });
            }
            return Ok(course);
        }

        // 3. إضافة كورس جديد إلى السيرفر (POST: api/products)
        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromBody] Course course)
        {
            if (course == null)
            {
                return BadRequest();
            }

            _context.Courses.Add(course);
            await _context.SaveChangesAsync(); // حفظ التغييرات في قاعدة البيانات

            return Ok(new { message = "تمت إضافة الكورس بنجاح", data = course });
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using TestASP.NET.Data;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace TestASP.NET.Pages
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public Employee Emp { get; set; }

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public string Message { get; set; }

        public List<string> Departments { get; set; } = new()
        {
            "IT",
            "HR",
            "Finance",
            "Marketing"
        };

        public void OnGet()
        {
            Message = "Enter employee data";
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Departments = new()
            {
                "IT",
                "HR",
                "Finance",
                "Marketing"
            };

            // ≈“«·… «· Õﬁﬁ „‰ ImagePath „‰ ModelState ·√‰‰« ”‰÷»ÿÂ ÌœÊÌ«
            ModelState.Remove("Emp.ImagePath");

            if (!ModelState.IsValid)
            {
                Message = "Please correct the errors in the form.";
                return Page();
            }

            // „⁄«·Ã… «·’Ê—… «·„—›Ê⁄…
            if (ImageFile != null && ImageFile.Length > 0)
            {
                // «· Õﬁﬁ „‰ «·«„ œ«œ
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("ImageFile", "Only JPG, PNG, or GIF files are allowed.");
                    return Page();
                }

                // «· Õﬁﬁ „‰ «·ÕÃ„ (√ﬁ’Ï 2MB)
                if (ImageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile", "File size must be less than 2MB.");
                    return Page();
                }

                // ≈‰‘«¡ «”„ ›—Ìœ ··’Ê—…
                var fileName = $"{Guid.NewGuid()}{extension}";

                //  ÕœÌœ „”«— «·Õ›Ÿ œ«Œ· wwwroot/images
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "images");

                // «· √ﬂœ „‰ ÊÃÊœ «·„Ã·œ
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, fileName);

                // Õ›Ÿ «·„·›
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                //  Œ“Ì‰ «·„”«— «·‰”»Ì ›Ì ﬁ«⁄œ… «·»Ì«‰« 
                Emp.ImagePath = $"/images/{fileName}";
            }
            else
            {
                // ≈–« ·„ Ì „ —›⁄ ’Ê—…° «” Œœ„ «·’Ê—… «·«› —«÷Ì…
                Emp.ImagePath = "/images/default-avatar.png";
            }

            // ÷»ÿ  «—ÌŒ «·≈‰‘«¡
            Emp.CreatedAt = DateTime.Now;

            _context.Employees.Add(Emp);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Employee {Emp.Name} created successfully!";
            return RedirectToPage("Index");
        }
    }
}
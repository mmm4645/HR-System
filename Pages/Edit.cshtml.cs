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
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EditModel(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public Employee Emp { get; set; }

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public List<string> Departments { get; set; } = new()
        {
            "IT",
            "HR",
            "Finance",
            "Marketing"
        };

        //  Õ„Ì· »Ì«‰«  «·„ÊŸ›
        public IActionResult OnGet(int id)
        {
            Emp = _context.Employees.FirstOrDefault(e => e.Id == id);

            if (Emp == null)
            {
                return RedirectToPage("Index");
            }

            return Page();
        }

        // Õ›Ÿ «· ⁄œÌ·« 
        public async Task<IActionResult> OnPostAsync()
        {
            Departments = new()
            {
                "IT",
                "HR",
                "Finance",
                "Marketing"
            };

            //  Ã«Â· «· Õﬁﬁ „‰ ImagePath ›Ì ModelState
            ModelState.Remove("Emp.ImagePath");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var empInDb = _context.Employees.FirstOrDefault(e => e.Id == Emp.Id);

            if (empInDb == null)
            {
                return RedirectToPage("Index");
            }

            //  ÕœÌÀ Ã„Ì⁄ «·ÕﬁÊ·
            empInDb.Name = Emp.Name;
            empInDb.Email = Emp.Email;
            empInDb.Phone = Emp.Phone;
            empInDb.Address = Emp.Address;
            empInDb.Age = Emp.Age;
            empInDb.Salary = Emp.Salary;
            empInDb.Department = Emp.Department;
            empInDb.HireDate = Emp.HireDate;

            // „⁄«·Ã… «·’Ê—… «·ÃœÌœ… ≈–«  „ —›⁄Â«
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

                // Õ–› «·’Ê—… «·ﬁœÌ„… ≈–« ﬂ«‰  „ÊÃÊœ… Ê·Ì”  «·’Ê—… «·«› —«÷Ì…
                if (!string.IsNullOrEmpty(empInDb.ImagePath) && empInDb.ImagePath != "/images/default-avatar.png")
                {
                    var oldFilePath = Path.Combine(_environment.WebRootPath, empInDb.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                // Õ›Ÿ «·’Ê—… «·ÃœÌœ…
                var fileName = $"{Guid.NewGuid()}{extension}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "images");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                empInDb.ImagePath = $"/images/{fileName}";
            }
            // ≈–« ·„  ı—›⁄ ’Ê—… ÃœÌœ…°  »ﬁÏ «·’Ê—… «·ﬁœÌ„… ﬂ„« ÂÌ

            await _context.SaveChangesAsync();

            TempData["Message"] = $"Employee {Emp.Name} updated successfully!";
            return RedirectToPage("Index");
        }
    }
}
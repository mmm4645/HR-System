using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TestASP.NET.Data;
using System.Linq;

namespace TestASP.NET.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedDepartment { get; set; }

        public List<Employee> FilteredEmployees { get; set; } = new();

        // ≈Õ’«∆Ì«  ”—Ì⁄…
        public int TotalCount { get; set; }
        public int DepartmentCount { get; set; }
        public decimal AverageSalary { get; set; }
        public int NewEmployeesCount { get; set; }

        public List<string> DepartmentsList { get; set; } = new();

        public void OnGet()
        {
            // «·Õ’Ê· ⁄·Ï Ã„Ì⁄ «·√ﬁ”«„ „‰ ﬁ«⁄œ… «·»Ì«‰«  (√Ê „‰ ﬁ«∆„… À«» …)
            DepartmentsList = _context.Employees
                .Select(e => e.Department)
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            var query = _context.Employees.AsQueryable();

            //  ÿ»Ìﬁ ›· — «·»ÕÀ
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                var term = SearchTerm.Trim();
                query = query.Where(e =>
                    e.Name.Contains(term) ||
                    e.Age.ToString().Contains(term) ||
                    e.Salary.ToString().Contains(term));
            }

            //  ÿ»Ìﬁ ›· — «·ﬁ”„
            if (!string.IsNullOrEmpty(SelectedDepartment))
            {
                query = query.Where(e => e.Department == SelectedDepartment);
            }

            FilteredEmployees = query.OrderBy(e => e.Name).ToList();

            // Õ”«» «·≈Õ’«∆Ì«  (»‰«¡ ⁄·Ï Ã„Ì⁄ «·„ÊŸ›Ì‰ »œÊ‰ ›·« —)
            var allEmployees = _context.Employees.ToList();
            TotalCount = allEmployees.Count;
            DepartmentCount = allEmployees.Select(e => e.Department).Distinct().Count();
            AverageSalary = allEmployees.Any() ? allEmployees.Average(e => e.Salary) : 0;
            NewEmployeesCount = allEmployees.Count(e => e.CreatedAt >= DateTime.Now.AddDays(-30));
        }

        public IActionResult OnPostDelete(int id)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.Id == id);

            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();

                TempData["Message"] = " „ «·Õ–› »‰Ã«Õ";
            }

            return RedirectToPage();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TestASP.NET.Data;

namespace TestASP.NET.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetailsModel(AppDbContext context)
        {
            _context = context;
        }

        public Employee Employee { get; set; }

        public IActionResult OnGet(int id)
        {
            Employee = _context.Employees.FirstOrDefault(e => e.Id == id);

            if (Employee == null)
            {
                return NotFound(); // √Ê RedirectToPage("Index")
            }

            return Page();
        }

        // œ«·… „”«⁄œ… ·Õ”«» „œ… «·Œœ„…
        public string GetEmploymentDuration()
        {
            if (Employee == null) return "";

            var today = DateTime.Today;
            var hireDate = Employee.HireDate;

            var years = today.Year - hireDate.Year;
            var months = today.Month - hireDate.Month;
            var days = today.Day - hireDate.Day;

            if (days < 0)
            {
                months--;
                days += DateTime.DaysInMonth(today.Year, today.Month == 1 ? 12 : today.Month - 1);
            }

            if (months < 0)
            {
                years--;
                months += 12;
            }

            if (years > 0)
                return $"{years} ”‰… Ê {months} ‘Â—";
            else if (months > 0)
                return $"{months} ‘Â— Ê {days} ÌÊ„";
            else
                return $"{days} ÌÊ„";
        }
    }
}
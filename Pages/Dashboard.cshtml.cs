using Microsoft.AspNetCore.Mvc.RazorPages;
using TestASP.NET.Data;
using System.Linq;
using System.Collections.Generic;
using System;

namespace TestASP.NET.Pages
{
    public class DashboardModel : PageModel
    {
        private readonly AppDbContext _context;

        public DashboardModel(AppDbContext context)
        {
            _context = context;
        }

        public int TotalEmployees { get; set; }
        public decimal AvgSalary { get; set; }
        public double AvgAge { get; set; }
        public int NewEmployees { get; set; }

        // ≈÷«›«  ÃœÌœ…
        public Employee? HighestSalaryEmployee { get; set; }
        public string TopDepartment { get; set; } = "";
        public int TopDepartmentCount { get; set; }
        public Employee? LatestEmployee { get; set; }

        public List<Employee> LastEmployees { get; set; } = new();

        // »Ì«‰«  «·—”Ê„ «·»Ì«‰Ì…
        public List<string> DepartmentLabels { get; set; } = new();
        public List<int> DepartmentCounts { get; set; } = new();
        public List<decimal> AvgSalaryByDept { get; set; } = new();

        public void OnGet()
        {
            var allEmployees = _context.Employees.ToList();

            TotalEmployees = allEmployees.Count;

            AvgSalary = allEmployees.Any() ? allEmployees.Average(e => e.Salary) : 0;
            AvgAge = allEmployees.Any() ? allEmployees.Average(e => e.Age) : 0;

            NewEmployees = allEmployees.Count(e => e.CreatedAt >= DateTime.Now.AddDays(-30));

            // √⁄·Ï —« »
            HighestSalaryEmployee = allEmployees.OrderByDescending(e => e.Salary).FirstOrDefault();

            // √ÕœÀ „ÊŸ›
            LatestEmployee = allEmployees.OrderByDescending(e => e.CreatedAt).FirstOrDefault();

            // √ﬂÀ— ﬁ”„ ⁄œœ«
            var deptGroups = allEmployees.GroupBy(e => e.Department)
                                         .Select(g => new { Dept = g.Key, Count = g.Count() })
                                         .OrderByDescending(x => x.Count)
                                         .FirstOrDefault();
            if (deptGroups != null)
            {
                TopDepartment = deptGroups.Dept;
                TopDepartmentCount = deptGroups.Count;
            }

            // ¬Œ— 5 „ÊŸ›Ì‰
            LastEmployees = allEmployees.OrderByDescending(e => e.CreatedAt).Take(5).ToList();

            //  ÃÂÌ“ »Ì«‰«  «·„Œÿÿ« 
            var deptData = allEmployees.GroupBy(e => e.Department)
                                       .Select(g => new
                                       {
                                           Department = g.Key,
                                           Count = g.Count(),
                                           AvgSal = g.Average(x => x.Salary)
                                       })
                                       .OrderByDescending(x => x.Count)
                                       .ToList();

            DepartmentLabels = deptData.Select(d => d.Department).ToList();
            DepartmentCounts = deptData.Select(d => d.Count).ToList();
            AvgSalaryByDept = deptData.Select(d => Math.Round(d.AvgSal, 2)).ToList();
        }
    }
}
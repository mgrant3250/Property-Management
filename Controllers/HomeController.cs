using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PropertyManagement.Models;
using System.Diagnostics;

namespace PropertyManagement.Controllers
{
    public class HomeController : Controller
    {
        private AssignmentContext context {  get; set; }

        public HomeController(AssignmentContext ctx) => context = ctx;
        /*public IActionResult Index()
        {
            var assignments = context.Assignments.OrderBy(a => a.DateAssigned).Include(a => a.Employee).ToList();
            return View(assignments);
        }*/

        public IActionResult Index(string? searchTerm)
        {
            var assignments = context.Assignments
                .OrderBy(a => a.DateAssigned)
                .Include(a => a.Employee)
                .AsQueryable();

            

            if (!string.IsNullOrEmpty(searchTerm))
            {
                assignments = assignments.Where(a => a.OwnerFirstName.Contains(searchTerm) ||
                                                      a.Employee.EmployeeFirstName.Contains(searchTerm) ||
                                                      a.Employee.EmployeeLastName.Contains(searchTerm) ||
                                                      a.Phone.Contains(searchTerm) ||
                                                      a.Address.Contains(searchTerm) ||
                                                      a.OwnerLastName.Contains(searchTerm));
            }

            
            return View(assignments.ToList());
        }


    }
}

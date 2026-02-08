using Microsoft.EntityFrameworkCore;

namespace PropertyManagement.Models
{
    public class AssignmentContext : DbContext
    {
        public AssignmentContext(DbContextOptions<AssignmentContext> options) : base(options) { }

        public DbSet<Assignment> Assignments { get; set; } = null!;
        public DbSet<Employee> Employees { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    EmployeeId = 1,
                    EmployeeFirstName = "John",
                    EmployeeLastName = "Doe"
                },
                new Employee
                {
                    EmployeeId = 2,
                    EmployeeFirstName = "Jane",
                    EmployeeLastName = "Doe"
                }
                );
            modelBuilder.Entity<Assignment>().HasData(
                new Assignment
                {
                    AssignmentId = 1,
                    DateAssigned = DateOnly.FromDateTime(DateTime.Now),
                    OwnerFirstName = "First",
                    OwnerLastName = "Last",
                    Address = "Address",
                    Phone = "555-5555",
                    ProblemDescription = "Description",
                    Completed = false,
                    EmployeeId = 1
                },
                new Assignment
                {
                    AssignmentId = 2,
                    DateAssigned = DateOnly.FromDateTime(DateTime.Now),
                    OwnerFirstName = "Sam",
                    OwnerLastName = "Smith",
                    Address = "Address",
                    Phone = "555-5554",
                    ProblemDescription = "Description2",
                    Completed = false,
                    EmployeeId = 1
                }
                );
        }


    }
}

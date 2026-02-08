namespace PropertyManagement.Models
{
    public class Employee
    {
        public Employee() => Assignments = new HashSet<Assignment>();
        public int EmployeeId { get; set; }

        public string EmployeeFirstName { get; set; } = string.Empty;

        public string EmployeeLastName { get; set; } = string.Empty;

        public ICollection<Assignment> Assignments { get; set; }

   
    }
}

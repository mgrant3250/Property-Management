using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace PropertyManagement.Models
{
    public class Assignment
    {
        public int AssignmentId { get; set; }

        [Required (ErrorMessage = "Must pick a date")]
        public DateOnly? DateAssigned { get; set; }

        [Required(ErrorMessage = "Must Enter Owner's First Name")]
        public string OwnerFirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Must Enter Owner's Last Name")]
        public string OwnerLastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Must Enter an address")]
        public string Address {  get; set; } = string.Empty;

        [Required(ErrorMessage = "Must Enter a Phone Number")]
        public string Phone {  get; set; } = string.Empty;
        [Required]
        public string ProblemDescription {  get; set; } = string.Empty;

        public bool? Completed { get; set; }
        
        [Range(1, 200000)]
        public int EmployeeId { get; set; }

        [ValidateNever]
        public Employee Employee { get; set; } = null!;
    }
}

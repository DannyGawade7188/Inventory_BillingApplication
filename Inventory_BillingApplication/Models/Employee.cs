using System.ComponentModel.DataAnnotations;

namespace Inventory_BillingApplication.Models
{
    public class Employee
    {
            public int Id { get; set; }

            [Required]
            public string OrgName { get; set; }

            [Required]
            public string Address { get; set; }

            [Required]
            public string Phone { get; set; }

            [Required]
            public string Mobile { get; set; }

            [Required, EmailAddress]
            public string Email { get; set; }

            public string? LoginId { get; set;}
        

    }
}

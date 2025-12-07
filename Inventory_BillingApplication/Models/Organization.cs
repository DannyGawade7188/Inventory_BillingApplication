using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory_BillingApplication.Models
{
    public class Organization
    {
        public int Id { get; set; }

        [Required]
        public string OrgName { get; set; }

        public string Address { get; set; }
        public string? City { get; set; }
        public string Pincode { get; set; }

        public string OwnerName { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }

        public string Website { get; set; }
        public string? GSTNumber { get; set; }

        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string AccountHolder { get; set; }
        public string? AccountNumber { get; set; }
        public string? IFSC { get; set; }

        public string? DrugLicense { get; set; }
        public string? UPI { get; set; }

        [NotMapped]
        public IFormFile LogoFile { get; set; }

        [NotMapped]
        public IFormFile StampFile { get; set; }

        [NotMapped]
        public IFormFile SignFile { get; set; }

        public string LogoPath { get; set; }
        public string? StampPath { get; set; }
        public string? SignPath { get; set; }

        public string? BillPrefix { get; set; }

        public string? LoginId { get; set; }
    }
}

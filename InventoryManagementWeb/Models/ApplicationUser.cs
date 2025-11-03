using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagementWeb.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Track when the user account was created
        [DataType(DataType.DateTime)]
        [Display(Name = "Date Created")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Track if the user account is active
        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        // Optional: Add any additional properties you need
        // public string FullName { get; set; }
        // public string? ProfilePicture { get; set; }
        // public DateTime? LastLoginDate { get; set; }
    }
}

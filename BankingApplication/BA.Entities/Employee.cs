using System.ComponentModel.DataAnnotations;

namespace BA.Entities;

public class Employee
{
    [Key]
    public int EmployeeId { get; set; }

    [Required]
    public string EmployeeName { get; set; } = "";

    [Required]
    public string Email { get; set; } = "";

    public decimal Salary { get; set; }

    public DateTime JoiningDate { get; set; }

    // Login credentials
    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    // Employee or Admin
    public string Role { get; set; } = "Employee";

    // Foreign key
    public int BranchId { get; set; }

    // Navigation property
    public Branch Branch { get; set; } = null!;
}

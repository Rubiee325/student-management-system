namespace StudentApi.Models;
using System;
using System.ComponentModel.DataAnnotations;
public class Student
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string Email { get; set; }
    public int? Age { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

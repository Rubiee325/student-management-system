using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Models;
using StudentApi.DTOs;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;

namespace StudentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public StudentsController(AppDbContext db)
    {
        _db = db;
    }
    private bool IsValidName(string name)
    {
        return Regex.IsMatch(name, "^[A-Za-z ]+$");
    }
    private bool IsValidEmail(string email)
    {
        return new EmailAddressAttribute().IsValid(email);
    }
    // [HttpGet]
    // public async Task<IActionResult> GetAll([FromQuery] string? search)
    // {
    //     var query = _db.Students.AsQueryable();

    //     if (!string.IsNullOrWhiteSpace(search))
    //     {
    //         search = search.ToLower();
    //         query = query.Where(s =>
    //             s.Name.ToLower().Contains(search) ||
    //             s.Email.ToLower().Contains(search));
    //     }

    //     var students = await query
    //         .OrderByDescending(s => s.CreatedAt)
    //         .Select(s => new StudentDto
    //         {
    //             Id = s.Id,
    //             Name = s.Name,
    //             Email = s.Email,
    //             Age = s.Age,
    //             CreatedAt = s.CreatedAt
    //         })
    //         .ToListAsync();

    //     return Ok(students);
    // }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _db.Students.FindAsync(id);
        if (student == null)
            return NotFound(new { success = false, message = "Student not found." });

        return Ok(new StudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            Age = student.Age,
            CreatedAt = student.CreatedAt
        });
    }
    [HttpGet]
public async Task<IActionResult> GetAll([FromQuery] string? search)
{
    var query = _db.Students.AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        if (int.TryParse(search, out int idValue))
        {
            query = query.Where(s => s.Id == idValue);
        }
        else
        {
            query = query.Where(s =>
                s.Name.Contains(search) ||
                s.Email.Contains(search));
        }
    }

    var students = await query
        .OrderByDescending(s => s.CreatedAt)
        .Select(s => new StudentDto
        {
            Id = s.Id,
            Name = s.Name,
            Email = s.Email,
            Age = s.Age,
            CreatedAt = s.CreatedAt
        })
        .ToListAsync();

    return Ok(students);
}

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
            return BadRequest(new { success = false, message = "Name is required." });

        if (!IsValidName(req.Name))
            return BadRequest(new { success = false, message = "Name must contain only alphabets." });

        if (string.IsNullOrWhiteSpace(req.Email))
            return BadRequest(new { success = false, message = "Email is required." });

        if (!IsValidEmail(req.Email))
            return BadRequest(new { success = false, message = "Email format is invalid." });

        var emailExists = await _db.Students.AnyAsync(s => s.Email == req.Email);
        if (emailExists)
            return BadRequest(new { success = false, message = "Email already exists." });

        var student = new Student
        {
            Name = req.Name,
            Email = req.Email,
            Age = req.Age
        };

        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = student.Id }, new StudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            Age = student.Age,
            CreatedAt = student.CreatedAt
        });
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentRequest req)
    {
        var student = await _db.Students.FindAsync(id);
        if (student == null)
            return NotFound(new { success = false, message = "Student not found." });

        if (!IsValidName(req.Name))
            return BadRequest(new { success = false, message = "Name must contain only alphabets." });

        if (!IsValidEmail(req.Email))
            return BadRequest(new { success = false, message = "Email format is invalid." });

        var emailExists = await _db.Students.AnyAsync(
            s => s.Email == req.Email && s.Id != id);

        if (emailExists)
            return BadRequest(new { success = false, message = "Email already exists." });

        student.Name = req.Name;
        student.Email = req.Email;
        student.Age = req.Age;

        await _db.SaveChangesAsync();

        return Ok(new { success = true, message = "Student updated." });
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _db.Students.FindAsync(id);

        if (student == null)
            return NotFound(new { success = false, message = "Student not found." });

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();

        return Ok(new { success = true, message = "Student deleted." });
    }
}

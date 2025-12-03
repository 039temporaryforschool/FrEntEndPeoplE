using System;
using System.ComponentModel.DataAnnotations;
namespace FrontEndPeople.Models;

public enum Gender
{
    Unknown = 0,
    Male = 1,
    Female = 2,
    Other = 3
}

public class People
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Required]
    public Gender Sex { get; set; } = Gender.Unknown;

    [Range(0, 150)]
    public int Age { get; set; } = 0;

    [DataType(DataType.Date)]
    public DateTime Birthdate { get; set; } = DateTime.Now;

    [Phone]
    public string PhoneNumber { get; set; } = "";
}

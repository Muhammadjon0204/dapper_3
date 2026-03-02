using System;

namespace Domain.Models;

public class Users
{

public int UserId { get; set; }
public string? Username { get; set; } = string.Empty;
public string? Email { get; set; } = string.Empty;
public string? FullName { get; set; } = string.Empty;
public DateTime RegistrationDate {get; set; } = DateTime.Now;

}

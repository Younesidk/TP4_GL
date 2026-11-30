namespace TP4_GL_Association.Models;

public class Person(
    string lastName,
    string firstName,
    string email,
    string login,
    string password)
{
    public string LastName { get; set; } = lastName;
    public string FirstName { get; set; } = firstName;
    public string Email { get; set; } = email;
    public string Login { get; set; } = login;
    public string Password { get; set; } = password;
}

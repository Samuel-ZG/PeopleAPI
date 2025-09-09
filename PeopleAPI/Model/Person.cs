using System.ComponentModel.DataAnnotations;

namespace PeopleAPI.Model;

public class Person
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = null;
    public string Lastname { get; set; } = null;
    public int Age { get; set; }
}
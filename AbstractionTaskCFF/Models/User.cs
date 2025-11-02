using AbstractionTaskCFF.Interface;

namespace AbstractionTaskCFF.Models;

public class User : Account, IPerson
{
    public int Id { get; private set; }
    public static int _counter = 0;
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public User(string name, string password,string email)  
    {
        Id = ++_counter;
        Name = name;
        Password = password;
        Email = email;

    }

    public  void ShowInfo()
    {
        Console.WriteLine($"Id :{Id} , Name: {Name} , Password: {Password}, Email: {Email}");
    }

  
}


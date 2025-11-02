using System;
using AbstractionTaskCFF.Models;


public class Program
{
    public static void Main()
    {
        
        Console.WriteLine("Name daxil et");
        string inputName = Console.ReadLine();
        Console.WriteLine("Email daxil et");
        string inputEmail = Console.ReadLine();
        Console.WriteLine("Password daxil et");
        string password;
        while (true)
        {
            password=Console.ReadLine();
            if (Account.CheckPassword(password))
            {
                
                break;

            }
            else
            {
                Console.WriteLine("Parolu duzgun yolla yaz brat");
            }
        }
        User user =new(inputName, password,inputEmail);
        
        Console.WriteLine("  1. Show info\n        2. Create new group");
        int inputUserNumber = int.Parse(Console.ReadLine());
        if (inputUserNumber == 1)
        {
            user.ShowInfo();
        }
        else if (inputUserNumber == 2)
        {
            Console.WriteLine("Group adi et");
            string groupName;
            while (true)
            {
                groupName = Console.ReadLine();
                if (Group.CheckGroupNo(groupName))
                {
                    break;

                }
                else
                {
                    Console.WriteLine("Qrup adin yolla yaz brat");
                }
            }
            Console.WriteLine("Say daxil adi et");
            int inputLimit;
            while (true)
            {
                inputLimit = int.Parse(Console.ReadLine());
                if (inputLimit >= 5 && inputLimit <= 18)
                {
                    break; 
                }
                else
                {
                    Console.WriteLine("Say duzgun deyl");
                }
                
            }
            
            Group group = new(groupName, inputLimit);
            while (true)
            {
                Console.WriteLine(
                    "1. Show all students\n        2. Get student by id\n        3. Add student\n        0. Quit\n");
                int inputNumber = int.Parse(Console.ReadLine());
                if (inputNumber == 1)
                {
                    group.GetAllStudents();

                }
                else if (inputNumber == 2)
                {
                    Console.WriteLine("Id adi et");
                    int inputid2 = int.Parse(Console.ReadLine());
                    group.GetStudent(inputid2);
                }
                else if (inputNumber == 3)
                {
                    Console.WriteLine("Student");
                    Console.WriteLine("Ad ve Soyad Daxil et");
                    string inputFullName = Console.ReadLine();
                    Console.WriteLine("Point  Daxil et");
                    int inputPoint = Convert.ToInt32(Console.ReadLine());
                    Student student = new(inputFullName,inputPoint);
                    group.AddStudent(student);
                }
                else if (inputNumber == 0)
                {
                    Console.WriteLine("Program bitdi");
                    break;

                }
            }
        }








    }
}
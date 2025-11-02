namespace AbstractionTaskCFF.Models;

public class Group
{
    public string GroupNo {get; set;}
    private int _studentLimit;
    public int Count = 0;

    public int StudentLimit
    {
        get => _studentLimit;
        set
        {
            while (true)
            {
                if ((value < 5 || value > 18))
                {
                    Console.WriteLine("limit en az 5 ve  enc ox 18 olmalidi");
                }
                else
                {
                    _studentLimit = value;
                    break;
                }
            }
            
            
        }
    }

    public Student[] Student { get; set; }
    
    public Group(string groupNo, int studentLimit)
    {
        GroupNo = groupNo;
        StudentLimit = studentLimit;
        Student = new Student[studentLimit];
    }

    public static bool  CheckGroupNo(string groupNo)
    {
        if (groupNo.Length < 5)
        {
            return false;
        }
        bool upperCase = char.IsUpper(groupNo[0]) && char.IsUpper(groupNo[1])  ;
        int count = 0;
        for (int i = 2; i<groupNo.Length; i++)
        {
            if (char.IsDigit(groupNo[i]))
            {
                count++;
                if (count == 3)
                {
                    return true;
                    
                }
            }
            
            
        }
        return false;

    }

    public void AddStudent(Student student)
    {
        if (Count >= StudentLimit)
        {
            Console.WriteLine("Qrup dolu");
            return;
        }
        Student[Count] = student;
        Count++;
        Console.WriteLine("Elave olundu");
    }

    public void GetStudent(int inputId)
    {
        bool found = false;
        
        foreach (Student person in Student)
        {
            if (person.Id == inputId && person.Id !=null)
            {
                Console.WriteLine("Ad " + person.Fullname + " Bal " + person.Point + "");
                found = true;
                break;
            }
        }

        if (!found)
        {
            Console.WriteLine("Bele idli istifadeci yoxdu");
        }
    }

    public void GetAllStudents()
    {
        if (Count == 0)
        {
            Console.WriteLine("Qrupda hələ tələbə yoxdur");
            return;
        }

        foreach (Student person in Student)
        {
            if (person != null)
            {
                Console.WriteLine($"Ad: {person.Fullname} \n Bal: {person.Point}");
            }
        }
    }
    
    
        
}
using AbstractionTaskCFF.Interface;

namespace AbstractionTaskCFF.Models
{
    public class Student : IPerson
    {
        public static int _counter = 0;
        public int Id { get; private set; }
        public string Fullname { get; set; }
        public int Point { get; set; }
    
        public Student(string fullname, int point)
        {
            Fullname = fullname;
            Point = point;
            Id = ++_counter;
        }

      
        public  void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}, Ad: {Fullname}, Bal: {Point}");
        }
    }
}

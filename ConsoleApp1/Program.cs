namespace ConsoleApp1
{ 
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public double Salary { get; set; }
        public DateTime HireDate { get; set; }
        public DateTime DOB { get; set; }

        public Employee(int id, string name, string title, double salary, DateTime hireDate, DateTime dob)
        {
            Id = id;
            Name = name;
            Title = title;
            Salary = salary;
            HireDate = hireDate;
            DOB = dob;
        }

        public void PrintData()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Salary: {Salary} EGP");
            Console.WriteLine($"Hire Date: {HireDate.ToShortDateString()}");
            Console.WriteLine($"Date of Birth: {DOB.ToShortDateString()}");
            Console.WriteLine("------------------------------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new Employee(1, "Ahmed Ali", "Software Engineer", 15000, new DateTime(2022, 5, 1), new DateTime(1995, 3, 15));
            Employee emp2 = new Employee(2, "Sara Mohamed", "HR Specialist", 12000, new DateTime(2023, 2, 10), new DateTime(1998, 7, 22));

            emp1.PrintData();
            emp2.PrintData();

            Console.ReadLine();
        }
    }
}

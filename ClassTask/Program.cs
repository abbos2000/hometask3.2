using ClassTask;

var employees = new List<Employee>()
{
    new Employee()
    {
        Id = 1,
        FirstName = "Alijon",
        LastName = "Zabirov",
        Age = 24,
        PhoneNumber = "881667007",
        Salary = 4000
    },
    new Employee()
    {
        Id = 2,
        FirstName = "Nurullo",
        LastName = "Sulaymonov",
        Age = 30,
        PhoneNumber = "908765432",
        Salary = 8000
    },
    new Employee()
    {
        Id = 3,
        FirstName = "Shodmon",
        LastName = "Inoyatzoda",
        Age = 26,
        PhoneNumber = "987009988",
        Salary = 7800
    },
};

//  Section-3
var newEmployees = new List<Employee>
{
    new Employee
    {
        Id = 4,
        FirstName = "Abbos",
        LastName = "Gulov",
        Age = 24,
        PhoneNumber = "002000020",
        Salary = 10000
    },
    new Employee
    {
        Id = 5,
        FirstName = "Ahmad",
        LastName = "Dodixudoev",
        Age = 17,
        PhoneNumber = "001001002",
        Salary = 8090
    }
};

employees.AddRange(newEmployees);
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName} | Age: {employee.Age}");
}

Console.WriteLine();
Console.WriteLine("-----------------------");
Console.WriteLine();

//  Section-4

var povozrastanie = employees.OrderBy(employee => employee.Salary);
foreach (var employee in povozrastanie)
{
    Console.WriteLine($"FirstName: {employee.FirstName}| Age: {employee.Age} | Salary: {employee.Salary}");
}

Console.WriteLine();
Console.WriteLine("///////////////////////////");
Console.WriteLine();

//  Section-5

var udalit = employees.RemoveAll(employee => employee.Age < 25);
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName} | Age: {employee.Age}");
}
Console.WriteLine();
Console.WriteLine("//////////////////////");
Console.WriteLine();

//  Section-6

var find1 = employees.FindAll(employee => employee.Salary > 5000);
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName}| Age: {employee.Age} | Salary: {employee.Salary}");
}
Console.WriteLine();
Console.WriteLine("/////////////////////////");
Console.WriteLine();

//  Section 7

var find2 = employees.FirstOrDefault(employee => employee.Id == 3);
if (find2 != null)
{
    employees.Remove(find2);
    Console.WriteLine($"its Deleted: {find2.LastName} | {find2.LastName}");
}

else
{
    Console.WriteLine("do not have this employee");
}
Console.WriteLine();
Console.WriteLine("Anather: ");
Console.WriteLine();
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName}| Age: {employee.Age} | Salary: {employee.Salary}");
}
Console.WriteLine();
Console.WriteLine("-----------------------");
Console.WriteLine();

//  Section-8

var exist = employees.Exists( employee => employee.FirstName == "dude");
if (!exist)
{
    employees.Insert(0, new Employee{FirstName = "dude"});
    Console.WriteLine("dude have first ******.");
}

else
{
    Console.WriteLine("dude is here");
}
Console.WriteLine();
Console.WriteLine("All of them: ");
Console.WriteLine();
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName}| Age: {employee.Age} | Salary: {employee.Salary}");
}
Console.WriteLine();
Console.WriteLine("------------------");
Console.WriteLine();

//  Section-9

var newEmployeess = new List<Employee>
{
    new Employee
    {
        Id = 4,
        FirstName = "Azizbek",
        LastName = "Sanginov",
        Age = 20,
        PhoneNumber = "099999999",
        Salary = 14000
    },
    new Employee
    {
        Id = 5,
        FirstName = "Muhammad",
        LastName = "Evazov",
        Age = 25,
        PhoneNumber = "010101001",
        Salary = 22000
    },
    new Employee
    {
        Id = 6,
        FirstName = "Halid",
        LastName = "Valid",
        Age = 90,
        PhoneNumber = "7766997788",
        Salary = 12000
    }
};

employees.InsertRange(3, newEmployeess);
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName} | Age: {employee.Age} | Salary: {employee.Salary}");
}
Console.WriteLine();
Console.WriteLine("///////////////////////");
Console.WriteLine();

//  Section-10

var poubivaniu = employees.OrderByDescending( employee => employee.Salary).ToList();
Console.WriteLine("Descending order:");
foreach (var employee in poubivaniu)
{
    Console.WriteLine($"FirstName: {employee.FirstName}| Age: {employee.Age} | Salary: {employee.Salary}");
}


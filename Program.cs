List<Person> employees = new List<Person>
{
  new Person("Jeppe", "Hauman", new DateOnly(1995, 3, 13), Gender.M),
  new Person("Anders", "Andersen", new DateOnly(1990, 4, 20), Gender.M),
  new Person("Hans", "Hansen", new DateOnly(1987, 7, 21), Gender.M),
  new Person("Ole", "Olsen", new DateOnly(1959, 12, 31), Gender.M),
  new Person("Grete", "Hansen", new DateOnly(1958, 1, 12), Gender.F),
  new Person("Andrea", "Jensen", new DateOnly(1998, 11, 11), Gender.F),
  new Person("Emilie", "Jakobsen", new DateOnly(1969, 5, 10), Gender.F),
  new Person("Laura", "Abrahamsen", new DateOnly(1957, 3, 29), Gender.F),
  new Person("Cecilie", "Knudsen", new DateOnly(1995, 6, 27), Gender.F),
  new Person("Amanda", "Madsen", new DateOnly(1993, 8, 5), Gender.F),
};

employees.Sort();

var females = PersonHelpers.GetEmployeesByGender(employees, Gender.F);
var males = PersonHelpers.GetEmployeesByGender(employees, Gender.M);
var closeToPension = PersonHelpers.GetEmployeesCloseToPension(employees);

Console.WriteLine($"All females");
foreach (var employee in females)
{
    Console.WriteLine($"{employee.FirstName} {employee.LastName} - {employee.GetAge()}");
}
Console.WriteLine();

Console.WriteLine($"All males");
foreach (var employee in males)
{
    Console.WriteLine($"{employee.FirstName} {employee.LastName} - {employee.GetAge()}");
}
Console.WriteLine();

Console.WriteLine($"Close to pension");
foreach (var employee in closeToPension)
{
    Console.WriteLine($"{employee.FirstName} {employee.LastName} - {employee.GetAge()}");
}
Console.WriteLine();

Console.WriteLine("Opret ny medarbejder");
Console.Write("Indtast fornavn: ");
string? firstName = Console.ReadLine();

Console.Write("Indtast efternavn: ");
string? lastName = Console.ReadLine();

Console.Write("Indtast fødselsdato: ");
DateOnly birthDate;
while (!DateOnly.TryParse(Console.ReadLine(), out birthDate))
{
    Console.WriteLine("Invalid date, try again!");
}

Console.Write("Indtast køn (M/F): ");
Gender sex;
while (!Enum.TryParse<Gender>(Console.ReadLine(), true, out sex))
{
    Console.WriteLine("Invalid sex, try again!");
}

var newEmployee = new Person(firstName!, lastName!, birthDate, sex);

if (employees.Contains(newEmployee))
{
    Console.WriteLine("This employee already exists");
}
else
{
    employees.Add(newEmployee);
    foreach (var employee in employees)
    {
        Console.WriteLine($"{employee.FirstName} {employee.LastName} - {employee.GetAge()}");
    }
}
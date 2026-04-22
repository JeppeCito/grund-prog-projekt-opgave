List<Person> employees = PersonHelpers.GenerateList();

employees.Sort();

Console.WriteLine("Every employee");
foreach (var employee in employees)
{
    Console.WriteLine($"{employee.FirstName} {employee.LastName} - {employee.GetAge()}");
}

var females = PersonHelpers.GetEmployeesByGender(employees, Gender.F);
var males = PersonHelpers.GetEmployeesByGender(employees, Gender.M);
var closeToPension = PersonHelpers.GetEmployeesCloseToPension(employees);

Console.WriteLine($"All females");
foreach (var employee in females)
{
    Console.WriteLine($"{employee.FirstName} {employee.LastName} - {PersonHelpers.CalcAge(employee.BirthDate)}");
}
Console.WriteLine();

Console.WriteLine($"All males");
foreach (var employee in males)
{
    Console.WriteLine($"{employee.FirstName} {employee.LastName} - {PersonHelpers.CalcAge(employee.BirthDate)}");
}
Console.WriteLine();

Console.WriteLine($"Close to pension");
foreach (var employee in closeToPension)
{
    Console.WriteLine($"{employee.FirstName} {employee.LastName} - {PersonHelpers.CalcAge(employee.BirthDate)}");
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
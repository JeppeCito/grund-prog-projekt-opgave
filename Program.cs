using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

Person.PensionAge = config.GetValue<int>("PensionAge");

var salaryRepo = new Salaries();

List<Person> employees = PersonHelpers.GenerateList();

employees.Sort();

Console.Clear();
bool isRunning = true;
while (isRunning)
{
    Console.WriteLine("\nVælg: ");
    Console.WriteLine("1) Registrer ny medarbejdere");
    Console.WriteLine("2) Vis alle medarbejdere");
    Console.WriteLine("3) Vis kvindelige medarbejdere");
    Console.WriteLine("4) Vis mandlige medarbejdere");
    Console.WriteLine("5) Vis medarbejdere som skal på pension indenfor 5 år");
    Console.WriteLine("6) Løn metrix");
    Console.WriteLine("7) Afslut");

    char input = Console.ReadKey(true).KeyChar;

    switch (input)
    {
        case '1':
            NewEmployeeFlow();
            break;

        case '2':
            ShowAllEmployees();
            break;

        case '3':
            ShowFemaleEmployees();
            break;

        case '4':
            ShowMaleEmployees();
            break;

        case '5':
            ShowCloseToPension();
            break;

        case '6':
            UpdateSalaryFlow();
            break;

        case '7':
            isRunning = false;
            break;
        default:
            break;
    }
}

void NewEmployeeFlow()
{
    Console.Clear();
    Console.WriteLine("Ny medarbejder");
    Console.Write("Angiv fornavn: ");
    string firstName = Console.ReadLine() ?? "";

    Console.Write("Angiv efternavn: ");
    string lastName = Console.ReadLine() ?? "";

    Console.Write("Angiv Fødselsdato: ");
    DateOnly birthDate;
    while (!DateOnly.TryParse(Console.ReadLine(), out birthDate))
    {
        Console.WriteLine("Invalid date, try again!");
    }

    Console.WriteLine("Vælg køn:");
    Gender gender;

    Console.WriteLine($"1) {Gender.M}");
    Console.WriteLine($"2) {Gender.F}");

    char genderInput = Console.ReadKey(true).KeyChar;

    switch (genderInput)
    {
        case '1':
            gender = Gender.M;
            break;
        case '2':
            gender = Gender.F;
            break;
        default:
            Console.WriteLine("Done goofed");
            return;
    }

    Console.WriteLine("Vælg afdeling:");
    Department department;

    Console.WriteLine($"1) {Department.Administration.ToPrettyString()}");
    Console.WriteLine($"2) {Department.SoftwareDevelopment.ToPrettyString()}");
    Console.WriteLine($"3) {Department.ServiceAndSupport.ToPrettyString()}");

    char departmentInput = Console.ReadKey(true).KeyChar;

    switch (departmentInput)
    {
        case '1':
            department = Department.Administration;
            break;
        case '2':
            department = Department.SoftwareDevelopment;
            break;
        case '3':
            department = Department.ServiceAndSupport;
            break;
        default:
            Console.WriteLine($"Done goofed. {departmentInput} er ikke en mulighed.");
            return;
    }

    var newEmployee = new Person(firstName, lastName, birthDate, gender, department);
    if (employees.Contains(newEmployee))
    {
        Console.WriteLine("This employee already exists");
    }
    else
    {
        employees.Add(newEmployee);
        employees.Sort();
        ShowAllEmployees();
    }
}

void ShowAllEmployees()
{
    Console.Clear();
    Console.WriteLine("Alle medarbejdere");

    var allEmployees = PersonHelpers.GetAllEmployees(employees);
    foreach (var employee in allEmployees)
    {
        Console.WriteLine(employee);
    }
}

void ShowFemaleEmployees()
{
    Console.Clear();
    Console.WriteLine("Alle kvindelige medarbejdere");

    var females = PersonHelpers.GetEmployeesByGender(employees, Gender.F);
    foreach (var employee in females)
    {
        Console.WriteLine(employee);
    }
}

void ShowMaleEmployees()
{
    Console.Clear();
    Console.WriteLine("Alle mandlige medarbejdere");

    var males = PersonHelpers.GetEmployeesByGender(employees, Gender.M);
    foreach (var employee in males)
    {
        Console.WriteLine(employee);
    }
}

void ShowCloseToPension()
{
    Console.Clear();
    Console.WriteLine("Tæt på pension");
    var closeToPension = PersonHelpers.GetEmployeesCloseToPension(employees);
    foreach (var employee in closeToPension)
    {
        double bonus = salaryRepo.GetBonus(employee.Department, employee.Sex);
        Console.WriteLine($"{employee.FirstName,-15} {employee.LastName,-15} {employee.Age.Value,-5} {employee.Department.ToPrettyString(),-25} Bonus: {bonus}");
    }
}

void UpdateSalaryFlow()
{
    Console.Clear();
    Console.WriteLine("Vælg afdeling");

    Console.WriteLine($"1) {Department.SoftwareDevelopment.ToPrettyString()}");
    Console.WriteLine($"2) {Department.Administration.ToPrettyString()}");
    Console.WriteLine($"3) {Department.ServiceAndSupport.ToPrettyString()}");

    char departmentInput = Console.ReadKey(true).KeyChar;

    Department department;
    switch (departmentInput)
    {
        case '1':
            department = Department.SoftwareDevelopment;
            break;

        case '2':
            department = Department.Administration;
            break;

        case '3':
            department = Department.ServiceAndSupport;
            break;
        default:
            Console.WriteLine("Done goofed");
            return;
    }

    Console.WriteLine("Vælg køn");
    Console.WriteLine($"1) {Gender.M}");
    Console.WriteLine($"2) {Gender.F}");

    char genderInput = Console.ReadKey(true).KeyChar;

    Gender gender;
    switch (genderInput)
    {
        case '1':
            gender = Gender.M;
            break;

        case '2':
            gender = Gender.F;
            break;

        default:
            Console.WriteLine("Done goofed.");
            return;
    }

    Console.Write("Indtast ny løn: ");
    double newSalary;

    while (!double.TryParse(Console.ReadLine(), out newSalary))
    {
        Console.WriteLine("Ugyldig løn. Eks. 50000");
    }

    double oldSalaray = salaryRepo.GetSalary(department, gender);
    salaryRepo.SetSalary(department, gender, newSalary);
    Console.WriteLine($"Gammel løn: {oldSalaray}, opdateret til {newSalary}");
}
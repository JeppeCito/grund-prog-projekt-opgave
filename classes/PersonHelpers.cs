public class PersonHelpers
{
    public static List<PersonRecord> GetEmployeesByGender(List<Person> employees, Gender sex)
    {
        return employees
            .Where(e => e.Sex == sex)
            .Select(e => new PersonRecord(e.FirstName, e.LastName, e.BirthDate, e.Sex, e.Age, e.Department)).ToList();
    }

    public static List<PersonRecord> GetEmployeesCloseToPension(List<Person> employees)
    {
        return employees
            .Where(e => e.YearsUntilPension.Years < 6)
            .Select(e => new PersonRecord(e.FirstName, e.LastName, e.BirthDate, e.Sex, e.Age, e.Department)).ToList();
    }

    public static List<PersonRecord> GetAllEmployees(List<Person> employees)
    {
        return employees.Select(e => new PersonRecord(e.FirstName, e.LastName, e.BirthDate, e.Sex, e.Age, e.Department)).ToList();
    }

    public static List<Person> GenerateList()
    {
        return new List<Person>
        {
            new Person("Jeppe", "Hauman", new DateOnly(1995, 3, 13), Gender.M, Department.SoftwareDevelopment),
            new Person("Anders", "Andersen", new DateOnly(1990, 4, 20), Gender.M, Department.Administration),
            new Person("Hans", "Hansen", new DateOnly(1987, 7, 21), Gender.M, Department.ServiceAndSupport),
            new Person("Ole", "Olsen", new DateOnly(1959, 12, 31), Gender.M, Department.SoftwareDevelopment),
            new Person("Grete", "Hansen", new DateOnly(1958, 1, 12), Gender.F, Department.Administration),
            new Person("Andrea", "Jensen", new DateOnly(1998, 11, 11), Gender.F, Department.ServiceAndSupport),
            new Person("Emilie", "Jakobsen", new DateOnly(1969, 5, 10), Gender.F, Department.SoftwareDevelopment),
            new Person("Laura", "Abrahamsen", new DateOnly(1957, 3, 29), Gender.F, Department.Administration),
            new Person("Cecilie", "Knudsen", new DateOnly(1995, 6, 27), Gender.F, Department.ServiceAndSupport),
            new Person("Amanda", "Madsen", new DateOnly(1993, 8, 5), Gender.F, Department.SoftwareDevelopment),
        };
    }

    public static int CalcAge(DateOnly birthDate)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Now);
        int age = today.Year - birthDate.Year;

        if (today < birthDate.AddYears(age)) age--;

        return age;
    }
}
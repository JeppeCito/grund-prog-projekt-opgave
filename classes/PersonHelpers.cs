public class PersonHelpers
{
    public static List<Person> GetEmployeesByGender(List<Person> employees, Gender sex)
    {
        return employees.Where(e => e.Sex == sex).ToList();
    }

    public static List<Person> GetEmployeesCloseToPension(List<Person> employees)
    {
        return employees.Where(e => (PensionAge - e.GetAge()) < 6).ToList();
    }
}
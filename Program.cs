List<Person> employees = new List<Person>
{
  new Person("Jeppe", "Hauman", new DateOnly(1995, 3, 13), Gender.M),
  new Person("Anders", "Andersen", new DateOnly(1990, 4, 20), Gender.M),
  new Person("Hans", "Hansen", new DateOnly(1987, 7, 21), Gender.M),
  new Person("Ole", "Olsen", new DateOnly(1959, 12, 31), Gender.M),
  new Person("Grete", "Hansen", new DateOnly(1958, 1, 12), Gender.F),
  new Person("Andrea", "Jensen", new DateOnly(1998, 11, 11), Gender.F),
  new Person("Emilie", "Jakobsen", new DateOnly(1969, 5, 10), Gender.F),
  new Person("Laura", "Abrahamsen", new DateOnly(1948, 3, 29), Gender.F),
  new Person("Cecilie", "Knudsen", new DateOnly(1995, 6, 27), Gender.F),
  new Person("Amanda", "Madsen", new DateOnly(1993, 8, 5), Gender.F),
};

employees.Sort();

foreach (var employee in employees)
{
    Console.WriteLine($"{employee.FirstName} {employee.LastName} - {employee.GetAge(employee.BirthDate)}");
}
;
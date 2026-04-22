public class Person : IComparable<Person>, IEquatable<Person>
{
    private DateOnly _birthDate;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly BirthDate
    {
        get => _birthDate;
        set
        {
            _birthDate = value;
            int years = PersonHelpers.CalcAge(value);
            Age = new Age(years);

            int yearsUntilPension = Age.Value - PensionAge;
            YearsUntilPension = new YearsUntilPension(yearsUntilPension);
        }
    }
    public Gender Sex { get; set; }

    public Age Age { get; set; }

    public YearsUntilPension YearsUntilPension { get; set; }

    public Department Department { get; set; }

    public Person(string firstName, string lastName, DateOnly birthDate, Gender sex, Department department)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
        Sex = sex;
        Department = department;
    }

    // public int GetAge()
    // {
    //     DateOnly today = DateOnly.FromDateTime(DateTime.Now);
    //     int age = today.Year - BirthDate.Year;

    //     if (today < BirthDate.AddYears(age)) age--;

    //     return age;
    // }

    public int CompareTo(Person? other)
    {
        if (other == null) return 1;

        return LastName.CompareTo(other.LastName);
    }

    public bool Equals(Person? other)
    {
        if (other == null) return false;
        return FirstName == other.FirstName && LastName == other.LastName && BirthDate == other.BirthDate && Sex == other.Sex;
    }

    public override string ToString()
    {
        return $"{FirstName,-15} {LastName,-15} {Age.Value,-5} {Department.ToPrettyString()}";
    }
}
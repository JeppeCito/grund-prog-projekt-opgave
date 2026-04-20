public class Person : IComparable<Person>, IEquatable<Person>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public Gender Sex { get; set; }

    public Person(string firstName, string lastName, DateOnly birthDate, Gender sex)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
        Sex = sex;
    }

    public int GetAge(DateOnly brithDate)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Now);
        int age = today.Year - brithDate.Year;

        if (today < brithDate.AddYears(age)) age--;

        return age;
    }

    public int CompareTo(Person? other)
    {
        if (other == null) return 1;

        return LastName.CompareTo(other.LastName);
    }

    public bool Equals(Person? other)
    {
        if (other is null) return false;

        return FirstName == other.FirstName && LastName == other.LastName && BirthDate == other.BirthDate && Sex == other.Sex;
    }
}

public enum Gender
{
    M,
    F
}
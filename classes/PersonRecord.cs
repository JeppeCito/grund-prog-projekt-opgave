public record PersonRecord(string FirstName, string LastName, DateOnly BirthDate, Gender Sex, Age Age) : IComparable<PersonRecord>
{
    public int CompareTo(PersonRecord? other)
    {
        if (other == null) return 1;

        return LastName.CompareTo(other.LastName);
    }

    public override string ToString()
    {
        return $"{FirstName} {LastName} - {Age}";
    }
}
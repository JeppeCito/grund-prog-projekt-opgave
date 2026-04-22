public struct Age
{
    public int Value { get; }

    public Age(DateOnly birthDate)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Now);
        int age = today.Year - birthDate.Year;

        if (today < birthDate.AddYears(age)) age--;

        Value = age;
    }
}
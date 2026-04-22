public class Salaries
{
    const int SOFTWARE_MALE_SALARY = 100000;
    const int SOFTWARE_FEMALE_SALARY = 100000;
    const int ADMIN_MALE_SALARY = 120000;
    const int ADMIN_FEMALE_SALARY = 120000;
    const int SERVICE_MALE_SALARY = 80000;
    const int SERVICE_FEMALE_SALARY = 80000;

    private readonly double[,] _departmentSalaries = new double[3, 4]
    {
        // Male Female / Salary Bonus
        {SOFTWARE_MALE_SALARY, SOFTWARE_FEMALE_SALARY, SOFTWARE_MALE_SALARY*2, SOFTWARE_FEMALE_SALARY *1.25}, // Software
        {ADMIN_MALE_SALARY, ADMIN_FEMALE_SALARY, ADMIN_MALE_SALARY*2, ADMIN_FEMALE_SALARY*1.25}, // Administration
        {SERVICE_MALE_SALARY, SERVICE_FEMALE_SALARY, SERVICE_MALE_SALARY*2, SERVICE_FEMALE_SALARY*1.25} // Service
    };



    public double GetBonus(Department department, Gender gender)
    {
        int row = (int)department;
        int column = gender == Gender.M ? 2 : 3;

        return _departmentSalaries[row, column];
    }

    public double GetSalary(Department department, Gender gender)
    {
        int row = (int)department;
        int column = gender == Gender.M ? 0 : 1;

        return _departmentSalaries[row, column];
    }
}
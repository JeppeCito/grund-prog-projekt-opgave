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

    private readonly double[,,] _departmentSalariesAndBonuses = new double[3, 2, 2]
    {
        {   // Software department
            { SOFTWARE_MALE_SALARY, SOFTWARE_MALE_SALARY * 2 }, // Male salary / bonus
            { SOFTWARE_FEMALE_SALARY, SOFTWARE_FEMALE_SALARY * 1.25 } // Female salary / bonus
        },
        {   // Administration department
            { ADMIN_MALE_SALARY, ADMIN_MALE_SALARY * 2 }, // Male salary / bonus
            { ADMIN_FEMALE_SALARY, ADMIN_FEMALE_SALARY * 1.25 } // Female salary / bonus
        },
        {   // Service and Support department
            { SERVICE_MALE_SALARY, SERVICE_MALE_SALARY * 2 }, // Male salary / bonus
            { SERVICE_FEMALE_SALARY, SERVICE_FEMALE_SALARY * 1.25 } // Female salary / bonus
        }
    };

    public void SetSalary(Department department, Gender gender, double newSalary)
    {
        int depIndex = (int)department;
        int genderIndex = (int)gender;

        // Salary
        _departmentSalariesAndBonuses[depIndex, genderIndex, 0] = newSalary;

        // Bonus
        _departmentSalariesAndBonuses[depIndex, genderIndex, 1] = (gender == Gender.M) ? newSalary * 2 : newSalary * 1.25;
    }

    public double GetBonus(Department department, Gender gender)
    {
        int depIndex = (int)department;
        int genderIndex = (int)gender;

        return _departmentSalariesAndBonuses[depIndex, genderIndex, 1];
    }

    public double GetSalary(Department department, Gender gender)
    {
        int depIndex = (int)department;
        int genderIndex = (int)gender;

        return _departmentSalariesAndBonuses[depIndex, genderIndex, 0];
    }
}
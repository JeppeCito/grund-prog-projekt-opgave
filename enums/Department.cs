public enum Department
{
    SoftwareDevelopment,
    Administration,
    ServiceAndSupport
}

public static class DepartmentExtension
{
    public static string ToPrettyString(this Department department)
    {
        return department switch
        {
            Department.Administration => "Administration",
            Department.SoftwareDevelopment => "Software Developement",
            Department.ServiceAndSupport => "Service and Support",
            _ => "NO DEPARTMENT?"
        };
    }
}
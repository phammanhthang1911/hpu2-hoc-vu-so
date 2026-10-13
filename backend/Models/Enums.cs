namespace Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Lecturer = "Lecturer";
    public const string Student = "Student";
}

public static class UserStatuses
{
    public const string Active = "Active";
    public const string Locked = "Locked";
}

public static class PublishStatuses
{
    public const string Draft = "Draft";
    public const string Pending = "Pending";
    public const string Published = "Published";
}

public static class ProgressStatuses
{
    public const string Started = "Started";
    public const string Completed = "Completed";
}

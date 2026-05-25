namespace Employee.DAL.Entity;

public class BaseEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsDeleted { get; set; } = false;
}
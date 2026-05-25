namespace Employee.DAL.DTOs;

public class EmployeeCreateDTO
{
    public string Name { get; set; }
    public decimal Salary { get; set; }
    public int DepartmentId { get; set; }
    public string EmailId { get; set; }
}
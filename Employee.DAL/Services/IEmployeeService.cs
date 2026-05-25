using Employee.DAL.DTOs;

namespace Employee.DAL.Services;

public interface IEmployeeService
{
    Task<object> GetEmployee(int? id);
    Task CreateEmployee(EmployeeCreateDTO entity);
    Task UpdateEmployee(EmployeeUpdateDTO entity);
    Task DeleteEmployee(int id);
}
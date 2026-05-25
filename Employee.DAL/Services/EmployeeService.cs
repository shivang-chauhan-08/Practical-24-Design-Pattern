using AutoMapper;
using Employee.DAL.DTOs;
using Employee.DAL.Repository;

namespace Employee.DAL.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _empRepo;
    private readonly IMapper _mapper;

    public EmployeeService(IEmployeeRepository empRepo, IMapper mapper)
    {
        _empRepo = empRepo;
        _mapper = mapper;
    }

    public async Task<object?> GetEmployee(int? id)
    {
        if(id == null)
        {
            var employees = await _empRepo.GetAll();
            return employees.Where(x => x.IsDeleted == false);
        }

        var employee = await _empRepo.GetById(id.Value);
        if (employee != null && employee.IsDeleted == false)
        {
            return employee;
        }
        return null;
    }

    public async Task CreateEmployee(EmployeeCreateDTO entity)
    {
        var employee = _mapper.Map<Entity.Employee>(entity);
        await _empRepo.Create(employee);
    }

    public async Task UpdateEmployee(EmployeeUpdateDTO entity)
    {
        var employee = _mapper.Map<Entity.Employee>(entity);
        await _empRepo.Update(employee);
    }

    public async Task DeleteEmployee(int id)
    {
        var employee = await _empRepo.GetById(id);
        employee.Status = false;
        await _empRepo.Delete(id);
    }
}
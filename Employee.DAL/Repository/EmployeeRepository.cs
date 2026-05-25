using Employee.DAL.Data;

namespace Employee.DAL.Repository;

public class EmployeeRepository : GenericRepo<Entity.Employee>, IEmployeeRepository
{
    public EmployeeRepository(ApplicationDBContext context) : base(context)
    {
        
    }
}
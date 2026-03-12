using StudentDemoApp.Entities;
using StudentDemoApp.Services.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

namespace StudentDemoApp.Services;

[UnitOfWork(IsDisabled = true)]
public class DepartmentService : ApplicationService
{
    private readonly IRepository<Department, Guid> _departmentRepository;

    public DepartmentService(IRepository<Department, Guid> departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<List<DTODepartment>> GetListAsync()
    {
        var items = await _departmentRepository.GetListAsync();

        return items
            .Select(item => new DTODepartment
            {
                Id = item.Id,
                Name = item.Name,
                Capacity = item.Capacity
            })
            .ToList();
    }

    public async Task<DTODepartment> CreateAsync(DTODepartment input)
    {
        try
        {
            var department = ObjectMapper.Map<DTODepartment, Department>(input);

            var inserted = await _departmentRepository.InsertAsync(department, autoSave: false);
            await UnitOfWorkManager.Current.SaveChangesAsync();

            return new DTODepartment
            {
                Id = inserted.Id,
                Name = inserted.Name,
                Capacity = inserted.Capacity
            };
        }
        catch (Exception ex)
        {
            Console.Write(ex);
            return new DTODepartment();
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        await _departmentRepository.DeleteAsync(id);
    }
}
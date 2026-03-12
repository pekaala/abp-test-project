using System;
using Microsoft.AspNetCore.SignalR;
using StudentDemoApp.Entities;
using StudentDemoApp.Hubs;
using StudentDemoApp.Services.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

namespace StudentDemoApp.Services;

public class StudentService : StudentDemoAppAppService
{
    private readonly IRepository<Student, Guid> _studentRepository;
    private readonly IHubContext<StudentHub> _hubContext;

    public StudentService(IRepository<Student, Guid> studentRepository, IHubContext<StudentHub> hubContext)
    {
        _studentRepository = studentRepository;
        _hubContext = hubContext;
    }

    public async Task<List<DTOStudent>> GetListAsync()
    {
        var queryable = await _studentRepository.WithDetailsAsync(x => x.Department);

        var items = await AsyncExecuter.ToListAsync(queryable);

        return items.Select(s => new DTOStudent
        {
            Id = s.Id,
            FirstName = s.FirstName,
            LastName = s.LastName,
            IdentityNumber = s.IdentityNumber,
            City = s.City,
            District = s.District,
            DepartmentId = s.DepartmentId,
            DepartmentName = s.Department?.Name
        }).ToList();
    }

    public async Task<DTOStudent> CreateAsync(DTOStudent input)
    {
        var student = new Student
        {
            FirstName = input.FirstName,
            LastName = input.LastName,
            IdentityNumber = input.IdentityNumber,
            City = input.City,
            District = input.District,
            DepartmentId = input.DepartmentId
        };

        var inserted = await _studentRepository.InsertAsync(student, autoSave: true);
        await UnitOfWorkManager.Current.SaveChangesAsync();

        var studentWithDept = await _studentRepository.WithDetailsAsync(x => x.Department);
        var fullData = studentWithDept.First(x => x.Id == inserted.Id);

        var dto = new DTOStudent
        {
            Id = fullData.Id,
            FirstName = fullData.FirstName,
            LastName = fullData.LastName,
            IdentityNumber = fullData.IdentityNumber,
            City = fullData.City,
            District = fullData.District,
            DepartmentId = fullData.DepartmentId,
            DepartmentName = fullData.Department?.Name
        };

        await _hubContext.Clients.All.SendAsync("StudentCreated", dto);
        return dto;
    }

    public async Task<DTOStudent> UpdateAsync(Guid id, DTOStudent input)
    {
        var student = await _studentRepository.GetAsync(id);

        student.FirstName = input.FirstName;
        student.LastName = input.LastName;
        student.IdentityNumber = input.IdentityNumber;
        student.City = input.City;
        student.District = input.District;
        student.DepartmentId = input.DepartmentId;

        var updated = await _studentRepository.UpdateAsync(student, autoSave: true);

        var dto = new DTOStudent
        {
            Id = updated.Id,
            FirstName = updated.FirstName,
            LastName = updated.LastName,
            IdentityNumber = updated.IdentityNumber,
            City = updated.City,
            District = updated.District,
            DepartmentId = updated.DepartmentId
        };

        await _hubContext.Clients.All.SendAsync("StudentUpdated", dto);
        return dto;
    }

    public async Task DeleteAsync(Guid id)
    {
        var student = await _studentRepository.FirstOrDefaultAsync(x => x.Id == id);

        var dto = new DTOStudent
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            IdentityNumber = student.IdentityNumber,
            City = student.City,
            District = student.District,
            DepartmentId = student.DepartmentId
        };
        await _studentRepository.DeleteAsync(id);
        await _hubContext.Clients.All.SendAsync("StudentDeleted", student);
    }
}
using System;

namespace StudentDemoApp.Services.Dtos;

public class DTODepartment
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; } = 0;
}

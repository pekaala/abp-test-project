using System;
using Volo.Abp.Domain.Entities;

namespace StudentDemoApp.Entities;

public class Department : BasicAggregateRoot<Guid>
{
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; } = 0;
    public List<Student> Students { get; set; } = new List<Student>();
}

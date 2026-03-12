using System;
using Riok.Mapperly.Abstractions;
using StudentDemoApp.Entities;
using StudentDemoApp.Services.Dtos;
using Volo.Abp.Mapperly;

namespace StudentDemoApp.ObjectMapping;

[Mapper]
public partial class StudentMapper : TwoWayMapperBase<Student, DTOStudent>
{
    public override partial DTOStudent Map(Student source);
    public override partial void Map(Student source, DTOStudent destination);

    public override partial Student ReverseMap(DTOStudent destination);
    public override partial void ReverseMap(DTOStudent destination, Student source);
}
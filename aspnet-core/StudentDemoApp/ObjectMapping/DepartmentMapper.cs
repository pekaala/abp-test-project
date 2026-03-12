using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Riok.Mapperly.Abstractions;
using StudentDemoApp.Entities;
using StudentDemoApp.Services.Dtos;
using Volo.Abp.Mapperly;

namespace StudentDemoApp.ObjectMapping;

[Mapper]
public partial class DepartmentMapper : TwoWayMapperBase<Department, DTODepartment>
{
    public override partial DTODepartment Map(Department source);
    public override partial void Map(Department source, DTODepartment destination);

    public override partial Department ReverseMap(DTODepartment destination);
    public override partial void ReverseMap(DTODepartment destination, Department source);
}
using WebAppBuilder.ComponentModel;
using WebAppBuilder.ComponentModel.Annotations;

namespace WebAppBuilder.AspNetCore.TestWeb.Models;

[Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_Title))]
public class EmployeeViewModel : ViewModel<EmployeeOperations>
{
    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_Name))]
    public string? Name { get; set; }

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_Gender))]
    public Gender? Gender { get; set; }

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_DateOfBirth))]
    public DateOnly? DateOfBirth { get; set; }

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_ContractStartDateTime))]
    public DateTime? ContractStartDateTime { get; set; }

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_StartOfTheWorkday))]
    public TimeOnly? StartOfTheWorkday { get; set; }

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_DailyWorkingTime))]
    public TimeSpan? DailyWorkingTime { get; set; }

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_WorkingDaysPerWeek))]
    public uint? WorkingDaysPerWeek { get; set; }

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_Integer))]
    public int? Integer { get; set; }

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_Salary))]
    public float? Salary { get; set; }

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_Address))]
    public Address Address { get; set; } = new();

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Employee_Comments))]
    [TextType(TextType.MultiLine)]
    public string? Comments { get; set; }
}

public enum Gender
{
    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Gender_Female))]
    Female,

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Gender_Male))]
    Male
}

public class Address
{
    [Display]
    public string? PostalCode { get; set; }

    [Display]
    public string? City { get; set; }

    [Display]
    public string? Street { get; set; }

    [Display]
    public string? HouseNumber { get; set; }
}

public class EmployeeOperations : FormOperationContainer
{
    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.EmployeeOperations_Save))]
    public SaveFormOperation? Save { get; }

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.EmployeeOperations_Cancel))]
    public CancelFormOperation? Cancel { get; }
}

using WebAppBuilder.ComponentModel;
using WebAppBuilder.ComponentModel.Annotations;

namespace WebAppBuilder.AspNetCore.TestWeb.Models;

[Display(ResourceType = typeof(Resource), Name = nameof(Resource.Demo_Title))]
public class DemoViewModel : ViewModel<DemoOperations>
{
    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Demo_Message))]
    [TextType(TextType.MultiLine)]
    public string? Message { get; set; }

    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.Demo_DateTime))]
    public DateTimeOffset? DateTime { get; set; }
}

public class DemoOperations : FormOperationContainer
{
    [Display(ResourceType = typeof(Resource), Name = nameof(Resource.DemoOperations_Save))]
    public SaveFormOperation? Save { get; }
}

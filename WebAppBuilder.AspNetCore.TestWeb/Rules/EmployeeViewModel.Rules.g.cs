#nullable enable annotations
#nullable disable warnings
using System;
using System.CodeDom.Compiler;
using LinqKit;
using RuLeR;
using RuLeR.Runtime.Lists;
using WebAppBuilder.AspNetCore.TestWeb.Models;

namespace WebAppBuilder.AspNetCore.TestWeb.Rules
{
    [GeneratedCode("WebAppBuilder Rules Designer", "1")]
    public partial class EmployeeViewModelRules : CustomRules<EmployeeViewModel>
    {
        public override void Build(IRulesBuilder<EmployeeViewModel> rules)
        {
            BuildGenerated(rules);
            BuildCustom(rules);
        }

        partial void BuildCustom(IRulesBuilder<EmployeeViewModel> rules);

        private static void BuildGenerated(IRulesBuilder<EmployeeViewModel> rules)
        {
            rules.Rule(m => m.Name, rb => rb.WithRequired(Linq.Func(() => Resource.Employee_Name_REQUIRED)).WithMaxLength(100U, Linq.Func(() => Resource.Employee_Name_MAXLENGTH)));
            rules.If(m => string.IsNullOrWhiteSpace(m.Name), b => b
                .Rule(m => m.Gender, rb => rb.WithHidden())
                .Rule(m => m.DateOfBirth, rb => rb.WithReadonly()));
            rules.If(m => m.Name == "asdf", b => b
                .Rule(m => m.Gender, rb => rb.WithList(() => new List { Items = new ListItem[] { new ListItem { Value = "Unknown", Text = Resource.Employee_Gender_Unknown }, new ListItem { Value = "Male", Text = Resource.Employee_Gender_Male }, new ListItem { Value = "Female", Text = Resource.Employee_Gender_Female } } })));
            rules.If(m => m.ContractStartDateTime != null, b => b
                .Rule(m => m.Integer, rb => rb.WithValueToSet(m => (DateTime.Now - m.ContractStartDateTime).Value.Days)));
            rules.If(m => m.Gender == Gender.Male, b => b
                .Rule(m => m.Address.City, rb => rb.WithHidden()));
        }
    }
}

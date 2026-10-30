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
            rules
                .Rule(m => m.Name, r => r.WithRequired(Linq.Func(() => Resource.Employee_Name_REQUIRED)))
                .If(m => string.IsNullOrWhiteSpace(m.Name), b => b
                    .Rule(m => m.Gender, r => r.WithHidden())
                    .Rule(m => m.DateOfBirth, r => r.WithReadonly())
                )
                .If(m => m.Name == "asd", b => b
                    .Rule(m => m.Gender, r => r.WithList(() => new List { Items = new ListItem[] { new ListItem { Value = "Unknown", Text = "Unknown" }, new ListItem { Value = "Male", Text = "Male" }, new ListItem { Value = "Female", Text = "Female" } } }))
                )
                .If(m => m.ContractStartDateTime != null, b => b
                    .Rule(m => m.Integer, r => r.WithValueToSet(m => (DateTime.Now - m.ContractStartDateTime).Value.Days))
                );
        }
    }
}

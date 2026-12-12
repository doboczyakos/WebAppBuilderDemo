#nullable enable annotations
#nullable disable warnings
using System.CodeDom.Compiler;
using RuLeR;
using WebAppBuilder.AspNetCore.TestWeb.Models;

namespace WebAppBuilder.AspNetCore.TestWeb.Rules
{
    [GeneratedCode("WebAppBuilder Rules Designer", "1")]
    public partial class DemoViewModelRules : CustomRules<DemoViewModel>
    {
        public override void Build(IRulesBuilder<DemoViewModel> rules)
        {
            BuildGenerated(rules);
            BuildCustom(rules);
        }

        partial void BuildCustom(IRulesBuilder<DemoViewModel> rules);

        private static void BuildGenerated(IRulesBuilder<DemoViewModel> rules)
        {
            rules.If(m => m.Message == "", b => { });
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekla.Structures.Plugins;

namespace MemberListPlugin
{
    public class Class1
    {
    }

    [Plugin("MemberListPlugin")]
    [PluginUserInterface("MemberListPlugin.Form1")]
    public class MemberListPlugin : PluginBase
    {
        public MemberListPlugin()
        {
        }

        public override List<InputDefinition> DefineInput()
        {
            return new List<InputDefinition>(); // No model picks needed
        }

        public override bool Run(List<InputDefinition> input)
        {
            Form1 form = new Form1();
            form.TopMost = true;
            form.Show();
           
            return true;
        }
    }
    
}

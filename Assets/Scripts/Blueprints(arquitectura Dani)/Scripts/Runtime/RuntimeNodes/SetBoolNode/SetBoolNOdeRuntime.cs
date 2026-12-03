using Blueprints_arquitectura_Dani_.Runtime;

namespace Blueprints_arquitectura_Dani_.Scripts.Runtime.RuntimeNodes.SetBoolNode
{
    public class SetBoolNOdeRuntime:RuntimeNode
    {
        public bool variable;
        public SetBoolNOdeRuntime(ref bool var)
        {
            this.variable = var;
        }
    }
}
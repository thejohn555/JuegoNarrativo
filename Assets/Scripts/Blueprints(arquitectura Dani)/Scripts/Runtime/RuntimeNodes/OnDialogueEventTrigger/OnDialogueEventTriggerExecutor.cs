using Blueprints_arquitectura_Dani_.Runtime;
using Blueprints_arquitectura_Dani_.Runtime.BaseClases;
using UnityEngine;

namespace Blueprints_arquitectura_Dani_.Scripts.Runtime.RuntimeNodes.OnDialogueEventTrigger
{
    public class OnDialogueEventTriggerExecutor:BlueprintNodeExecutor<OnDialogueEventTriggerRuntime>
    {
        protected override int OnExecute(OnDialogueEventTriggerRuntime node, BlueprintDirector ctx, GameObject obj)
        {
            if (node.id == BlueprintMediator.Instance.LasDialogueEventid)
            {
                return 0;
            }
            else
            {
                return -1;
            }
        }
    }
}
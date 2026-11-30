using Blueprints_arquitectura_Dani_.Runtime.BaseClases;
using UnityEngine;

namespace Blueprints_arquitectura_Dani_.Runtime.RuntimeNodes.OnInteractNpcNode
{
    public class OnInteractNpcExecutor:BlueprintNodeExecutor<OnInteractNpcRuntime>
    {
        protected override int OnExecute(OnInteractNpcRuntime node, BlueprintDirector ctx, GameObject obj)
        {
            var mgr = BlueprintsEventManager.Instance;
            // Debug.LogError($"[InteractExec] requiredGuid del nodo: '{node.requiredGuid}'");
            // Debug.LogError($"[InteractExec] ¿IsHoldingItem conectado? {mgr.IsHoldingItem != null}");
            
            if (string.IsNullOrEmpty(node.requiredGuid))
            {
                // Debug.LogError("Sin item requerido");
                return -1;
            }
            else if (BlueprintsEventManager.Instance.IsHoldingItem?.Invoke(node.requiredGuid) == true)
            {
                // Debug.Log("IsHoldingItem true");
                // Debug.Log($"[InteractExec] destroy={node.destroy}");
                if (node.destroy)
                 {
                //     Debug.Log("Consume Item");
                    BlueprintsEventManager.Instance.ConsumeItem();
                }
                // Debug.Log("IsHoldingItem true");
                return 0;
            }
            else
            {
                // Debug.Log("IsHoldingItem false");
                return -1;
            }
        }
    }
}
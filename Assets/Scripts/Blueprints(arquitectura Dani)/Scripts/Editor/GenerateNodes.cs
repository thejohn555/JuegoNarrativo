using Blueprints_arquitectura_Dani_.Editor.Blueprints_arquitectura_Dani_.Editor;
using UnityEditor;

namespace Blueprints_arquitectura_Dani_.Editor.Blueprints_arquitectura_Dani_.Scripts.Editor
{
    //Esto sobre escribe todos los nodos de nuevo es una herramienta de debug
    public static class GenerateNodes
    {
        [MenuItem("Blueprints/Generar Nodes")]
        private static void Generate()
        {
            NodeGenerator.GenerateAll();
        }
    }
}
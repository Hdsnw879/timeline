#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

namespace Hdjsnsi.StateMachine.Editor
{
    public class CreateStateScript
    {
        [MenuItem("Assets/Create/Hdjsnsi/StateMachine/State Script", priority = 81)]
        public static void CreateScript()
        {
            // ✅ Sử dụng Unity's built-in script creation system
            string templatePath = CreateScriptTemplate();
            ProjectWindowUtil.CreateScriptAssetFromTemplateFile(templatePath, "NewStateScript.cs");
        }
        private static string CreateScriptTemplate()
        {
            string templateContent = @"using UnityEngine;
using Hdjsnsi.StateMachine;
using System.Collections.Generic;

// TODO: Replace 'EntityType' with the actual class this state targets (e.g., Character, Monster, Player, etc.)
public class #SCRIPTNAME# : State<EntityType>
{
    public override EntityType Instance { get; set; }

    // Called when this state is first activated
    public override void Enter()
    {
        
    }

    // Called every frame while this state is active 
    public override void Update()
    {
        
    }
    
    // Last called of this state when object change state
    public override void Exit()
    {
        
    }
    // Even have FixedUpdate and LateUpdate
}";

            // ✅ Tạo temp template file
            string tempPath = Path.Combine(Application.temporaryCachePath, "InputStateTemplate.cs.txt");
            File.WriteAllText(tempPath, templateContent);
            return tempPath;
        }
        private static string GetSelectedPathOrFallback()
        {
            string path = AssetDatabase.GetAssetPath(Selection.activeObject);
            if (string.IsNullOrEmpty(path))
                return "Assets";
            else if (Path.GetExtension(path) != "")
                return path.Replace(Path.GetFileName(path), "");
            return path;
        }
    }
}
#endif
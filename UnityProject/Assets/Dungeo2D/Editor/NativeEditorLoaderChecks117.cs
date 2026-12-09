using System;
using UnityEditor;
using UnityEngine;
public static class NativeEditorLoaderChecks117 {
    public static void Run(){
        if(!Application.isBatchMode)throw new Exception("Separate batch project required");
        // Deliberately remove Unity's editor plugin mapping. The direct loader must still work.
        var plugin=AssetImporter.GetAtPath("Assets/Plugins/macOS/libdungeo_native_v5.dylib") as PluginImporter;
        if(!plugin)throw new Exception("Native asset missing");
        plugin.SetCompatibleWithEditor(false);plugin.SaveAndReimport();
        if(plugin.GetCompatibleWithEditor())throw new Exception("Could not disable mapping for regression fixture");
        Debug.Log("DUNGEO_NATIVE117_EDITOR_MAPPING_DISABLED_FOR_FIXTURE");
        DarkForestChecks100.RunFromPrologue();
    }
}

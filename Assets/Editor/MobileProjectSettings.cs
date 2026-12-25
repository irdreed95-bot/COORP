#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CorruptState.Editor
{
    public static class MobileProjectSettings
    {
        [MenuItem("CORRUPT STATE/Apply Android Mobile Defaults")]
        public static void Apply()
        {
            PlayerSettings.companyName = "CORRUPT STATE Studio";
            PlayerSettings.productName = "CORRUPT STATE RP";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.corruptstate.rp");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Android, ApiCompatibilityLevel.NET_Standard);
            Debug.Log("CORRUPT STATE Android mobile defaults applied.");
        }
    }
}
#endif
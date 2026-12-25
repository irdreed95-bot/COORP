#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace CorruptState.Editor
{
    public sealed class EnsurePrototypeSceneBeforeBuild : IPreprocessBuildWithReport
    {
        public int callbackOrder => -1000;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (!File.Exists("Assets/Scenes/Prototype.unity"))
                PrototypeSceneBuilder.Generate();

            if (report.summary.platform == BuildTarget.Android)
                MobileProjectSettings.Apply();
        }
    }
}
#endif

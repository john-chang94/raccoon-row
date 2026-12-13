using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DumpsterDynasty.Editor
{
    // Build 11 compiled successfully with a stale MonoScript import whose GetClass()
    // was null. Unity only warned, then serialized a scene without its controller.
    // Check both the imported asset and the scene being packaged. Do not repair or
    // silently replace either here: a fresh, isolated import must pass these checks.
    [BuildCallbackVersion(1)]
    public sealed class CourtyardBuildPreflight : IPreprocessBuildWithReport, IProcessSceneWithReport
    {
        internal const string ScenePath = "Assets/DumpsterDynasty/Scenes/Courtyard.unity";
        internal const string ScriptPath = "Assets/DumpsterDynasty/Runtime/CourtyardView.cs";
        private const string ScriptGuid = "e296757c68590466493eba50a69d47cd";
        public int callbackOrder => -10000;

        public void OnPreprocessBuild(BuildReport report) => ValidateScriptBinding();

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            // The callback also runs when entering Editor Play Mode. Keep that path
            // and its disposable test scenes unchanged.
            if (!BuildPipeline.isBuildingPlayer) return;
            if (scene.path != ScenePath)
                Fail("Unexpected player scene: " + scene.path);
            ValidateScriptBinding();
            ValidateScene(scene);
            Debug.Log("COURTYARD_BUILD_PREFLIGHT_PASS: normal entry scene, bound active controller and camera.");
        }

        internal static void ValidateScriptBinding()
        {
            var script = AssetDatabase.LoadAssetAtPath<MonoScript>(ScriptPath);
            if (script == null || AssetDatabase.AssetPathToGUID(ScriptPath) != ScriptGuid ||
                script.GetClass() != typeof(CourtyardView))
                Fail("CourtyardView script import is unbound or incorrect. Re-export from a clean isolated checkout " +
                    "without a copied Library; do not sign or upload this export.");
        }

        internal static void ValidateScene(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded) Fail("Courtyard entry scene is not loaded.");
            var objects = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Select(transform => transform.gameObject).ToArray();
            if (objects.Any(go => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go) != 0))
                Fail("Courtyard entry scene contains a missing script.");
            var views = objects.SelectMany(go => go.GetComponents<CourtyardView>()).ToArray();
            if (views.Length != 1 || !views[0].enabled || !views[0].gameObject.activeInHierarchy)
                Fail("Courtyard entry scene requires exactly one active, enabled CourtyardView.");
            var boundScript = MonoScript.FromMonoBehaviour(views[0]);
            if (boundScript == null || AssetDatabase.GetAssetPath(boundScript) != ScriptPath ||
                boundScript.GetClass() != typeof(CourtyardView))
                Fail("Courtyard scene controller is not bound to its canonical script.");
            if (!objects.SelectMany(go => go.GetComponents<Camera>())
                .Any(camera => camera.enabled && camera.gameObject.activeInHierarchy))
                Fail("Courtyard entry scene has no active camera.");
        }

        private static void Fail(string reason) => throw new BuildFailedException("Courtyard startup gate: " + reason);
    }
}

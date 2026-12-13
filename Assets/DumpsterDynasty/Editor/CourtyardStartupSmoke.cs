using System;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DumpsterDynasty.Editor
{
    public static class CourtyardStartupSmoke
    {
        public static void Run()
        {
            CourtyardBuildPreflight.ValidateScriptBinding();
            var scene = EditorSceneManager.OpenPreviewScene(CourtyardBuildPreflight.ScenePath);
            try
            {
                CourtyardBuildPreflight.ValidateScene(scene);
                CourtyardView view = null;
                Camera camera = null;
                foreach (var root in scene.GetRootGameObjects())
                {
                    if (view == null) view = root.GetComponentInChildren<CourtyardView>(true);
                    if (camera == null) camera = root.GetComponentInChildren<Camera>(true);
                }
                view.enabled = false;
                Reject(() => CourtyardBuildPreflight.ValidateScene(scene), "exactly one active");
                view.enabled = true;
                view.gameObject.SetActive(false);
                Reject(() => CourtyardBuildPreflight.ValidateScene(scene), "exactly one active");
                view.gameObject.SetActive(true);
                var duplicate = view.gameObject.AddComponent<CourtyardView>();
                Reject(() => CourtyardBuildPreflight.ValidateScene(scene), "exactly one active");
                UnityEngine.Object.DestroyImmediate(duplicate);
                camera.enabled = false;
                Reject(() => CourtyardBuildPreflight.ValidateScene(scene), "no active camera");
                camera.enabled = true;
                CourtyardBuildPreflight.ValidateScene(scene);
                UnityEngine.Object.DestroyImmediate(view);
                Reject(() => CourtyardBuildPreflight.ValidateScene(scene), "exactly one active");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
            Debug.Log("COURTYARD_STARTUP_SMOKE_PASS: canonical binding/scene accepted; absent, disabled, inactive, duplicate controller and disabled camera rejected; source scene untouched.");
        }

        private static void Reject(Action action, string expected)
        {
            try { action(); }
            catch (BuildFailedException exception)
            {
                if (exception.Message.Contains(expected)) return;
                throw;
            }
            throw new Exception("Startup guard did not reject: " + expected);
        }
    }
}

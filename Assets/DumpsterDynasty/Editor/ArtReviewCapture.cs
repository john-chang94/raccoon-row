using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DumpsterDynasty.Editor
{
    // Editor-only evidence capture of the actual final Game view, including IMGUI.
    public static class ArtReviewCapture
    {
        [MenuItem("Window/Raccoon Row/Art Review/Capture Portrait")]
        public static void Capture()
        {
            if (!EditorApplication.isPlaying)
                throw new InvalidOperationException("Start Courtyard Play Mode before capturing.");
            var host = new GameObject("Art review capture") { hideFlags = HideFlags.HideAndDontSave };
            host.AddComponent<ArtReviewCaptureRunner>().StartCoroutine(ArtReviewCaptureRunner.CaptureFrame(host));
        }
    }

    public sealed class ArtReviewCaptureRunner : MonoBehaviour
    {
        public static IEnumerator CaptureFrame(GameObject host)
        {
            yield return new WaitForEndOfFrame();
            var pixels = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            pixels.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
            pixels.Apply();
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal),
                "Library/Logs/RaccoonRow-art-refinement-20261211/captures");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff") + ".png");
            File.WriteAllBytes(path, pixels.EncodeToPNG());
            Debug.Log("RR_ART_CAPTURE " + path + " " + Screen.width + "x" + Screen.height);
            Destroy(pixels); Destroy(host);
        }
    }
}

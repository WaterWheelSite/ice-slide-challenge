using System.IO;
using IceSlide.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IceSlide.EditorTools
{
    /// <summary>Builds Assets/Scenes/Greybox.unity programmatically (one GameObject with the controller + IMGUI renderer, camera, both stage TextAssets).</summary>
    public static class GreyboxSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Greybox.unity";

        [MenuItem("Ice Slide/Build Greybox Scene")]
        public static void BuildGreyboxSceneMenu()
        {
            BuildGreyboxScene();
        }

        /// <summary>Batch-mode entry: Unity -batchmode -executeMethod IceSlide.EditorTools.GreyboxSceneBuilder.BatchBuildScene</summary>
        public static void BatchBuildScene()
        {
            BuildGreyboxScene();
            EditorApplication.Exit(0);
        }

        public static void BuildGreyboxScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(11, 27, 46, 255);
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();

            GameObject gameGo = new GameObject("GreyboxGame");
            GreyboxGameController controller = gameGo.AddComponent<GreyboxGameController>();
            controller.stageP1 = AssetDatabase.LoadAssetAtPath<TextAsset>(StageImportMenu.StageDir + "/LVL-01-01.json");
            controller.stageP2 = AssetDatabase.LoadAssetAtPath<TextAsset>(StageImportMenu.StageDir + "/LVL-02-01.json");
            if (controller.stageP1 == null) Debug.LogError("[Greybox] LVL-01-01.json TextAsset not found");
            if (controller.stageP2 == null) Debug.LogError("[Greybox] LVL-02-01.json TextAsset not found");
            if (gameGo.GetComponent<GreyboxRenderer>() == null) gameGo.AddComponent<GreyboxRenderer>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new EditorBuildSettingsScene[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Greybox] Built " + ScenePath + " (P1=" + (controller.stageP1 != null) + ", P2=" + (controller.stageP2 != null) + ")");
        }
    }
}

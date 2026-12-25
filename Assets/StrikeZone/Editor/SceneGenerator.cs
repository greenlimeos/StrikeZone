using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using StrikeZone.UI;

namespace StrikeZone.Editor
{
    public static class SceneGenerator
    {
        [MenuItem("Strike Zone/Make Boot Scene")]
        public static void Boot() => Generate("Boot");
        [MenuItem("Strike Zone/Make Menu Scene")]
        public static void Menu() => Generate("Menu");
        [MenuItem("Strike Zone/Make Gameplay Scene")]
        public static void Gameplay() => Generate("Gameplay");

        private static void Generate(string name)
        {
            const string folder = "Assets/StrikeZone/Scenes";
            var path = folder + "/" + name + ".unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
            {
                Debug.LogWarning("Strike Zone: existing scene preserved: " + path);
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets/StrikeZone", "Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject(name + " Systems");
            var root = new GameObject("UI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeArea));
            safe.transform.SetParent(root.transform, false);
            var rect = safe.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            EditorSceneManager.SaveScene(scene, path);
            AssetDatabase.SaveAssets();
        }
    }
}

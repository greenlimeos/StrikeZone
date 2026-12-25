using UnityEngine;

namespace StrikeZone.UI
{
    [DisallowMultipleComponent, RequireComponent(typeof(RectTransform))]
    public sealed class SafeArea : MonoBehaviour
    {
        private RectTransform panel;
        private Rect previous;
        private Vector2Int resolution;
        private void OnEnable() { panel = GetComponent<RectTransform>(); resolution = Vector2Int.zero; Refresh(); }
        private void Update() => Refresh();
        private void Refresh()
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            var area = Screen.safeArea;
            if (size.x <= 0 || size.y <= 0 || (size == resolution && area == previous)) return;
            resolution = size; previous = area;
            panel.anchorMin = new Vector2(area.xMin / size.x, area.yMin / size.y);
            panel.anchorMax = new Vector2(area.xMax / size.x, area.yMax / size.y);
            panel.offsetMin = panel.offsetMax = Vector2.zero;
        }
    }
}

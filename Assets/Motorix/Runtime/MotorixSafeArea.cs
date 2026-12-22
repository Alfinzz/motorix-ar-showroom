using UnityEngine;

namespace Motorix
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class MotorixSafeArea : MonoBehaviour
    {
        private Rect lastArea;
        private Vector2Int lastSize;
        private RectTransform region;

        private void Awake() => region = (RectTransform)transform;

        private void LateUpdate()
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            Rect area = Screen.safeArea;
            if (size.x == 0 || size.y == 0 || (size == lastSize && area == lastArea))
                return;

            lastArea = area;
            lastSize = size;
            region.anchorMin = new Vector2(area.xMin / size.x, area.yMin / size.y);
            region.anchorMax = new Vector2(area.xMax / size.x, area.yMax / size.y);
            region.offsetMin = Vector2.zero;
            region.offsetMax = Vector2.zero;
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using Valley.Application;

namespace Valley.Presentation
{
    public static class CounterMenu
    {
        public static void Show(ICounter counter)
        {
            new GameObject("Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var canvas = new GameObject("Menu", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            RectTransform Panel(string name, Transform parent, float bottom, float top, float margin)
            {
                var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
                rect.SetParent(parent, false);
                rect.anchorMin = new Vector2(margin, bottom);
                rect.anchorMax = new Vector2(1 - margin, top);
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                return rect;
            }

            Text Label(RectTransform rect, string value, int size)
            {
                var label = rect.gameObject.AddComponent<Text>();
                label.font = font;
                label.fontSize = size;
                label.alignment = TextAnchor.MiddleCenter;
                label.text = value;
                label.raycastTarget = false;
                label.resizeTextForBestFit = true;
                label.resizeTextMaxSize = size;
                return label;
            }

            var root = Panel("Night", canvas.transform, 0, 1, 0);
            root.gameObject.AddComponent<Image>().color = new Color32(17, 38, 49, 255);
            Label(Panel("Title", root, .55f, .78f, .05f), "La Vallée\ndes lanternes", 90);
            var action = Panel("Increment", root, .32f, .44f, .14f);
            var image = action.gameObject.AddComponent<Image>();
            image.color = new Color32(255, 197, 111, 255);
            var button = action.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var text = Label(Panel("Value", action, 0, 1, 0), "", 60);
            text.color = new Color32(17, 38, 49, 255);
            void Refresh() => text.text = "Compteur : " + counter.Value;
            Refresh();
            button.onClick.AddListener(() => { counter.Increment(); Refresh(); });
            Label(Panel("Hint", root, .20f, .30f, .06f), "Touchez le compteur pour ajouter 1", 42);
        }
    }
}

using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Motorix.Editor
{
    internal sealed class ShowroomUi
    {
        private static readonly Color Background = new Color32(16, 17, 20, 255);
        private static readonly Color Surface = new Color32(32, 34, 40, 255);
        private static readonly Color Accent = new Color32(255, 87, 51, 255);
        private static readonly Color White = new Color32(245, 245, 245, 255);
        private static readonly Color Muted = new Color32(174, 179, 189, 255);

        private readonly Font display = LoadFont("BarlowCondensed-Bold");
        private readonly Font body = LoadFont("Barlow-Medium");
        private readonly RectTransform canvas;
        private readonly RectTransform safeArea;
        private readonly RectTransform column;
        private readonly Navigasi navigation;

        internal ShowroomUi()
        {
            var root = new GameObject("Showroom Canvas", typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster), typeof(Navigasi));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.referenceResolution = new Vector2(1080, 1920);
            canvas = (RectTransform)root.transform;
            navigation = root.GetComponent<Navigasi>();

            safeArea = Rect("Safe Area", canvas);
            safeArea.gameObject.AddComponent<MotorixSafeArea>();
            column = Rect("Content", safeArea, .5f, 0f, .5f, 1f, -468, 0, 468, 0);
            new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        internal void MainMenu(Texture2D hero, Texture2D marker)
        {
            var background = Panel("Graphite Background", canvas, Background);
            background.transform.SetAsFirstSibling();
            var heroWindow = Rect("Hero Window", safeArea, .5f, .365f, .5f, .765f, -540, 0, 540, 0);
            heroWindow.SetAsFirstSibling();
            heroWindow.gameObject.AddComponent<RectMask2D>();
            var heroImage = Picture("Showroom Photography", heroWindow, hero);
            var aspect = heroImage.gameObject.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            aspect.aspectRatio = (float)hero.width / hero.height;
            Gradient("Top Edge", heroWindow, .73f, 1f, Background, false);
            Gradient("Lower Edge", heroWindow, 0f, .30f, Background, true);

            var menu = Rect("Menu", column);
            var menuGroup = menu.gameObject.AddComponent<CanvasGroup>();
            BracketLogo(Rect("Brand", menu, 0f, .929f, 1f, .929f, 0, -44, 0, 44));
            var titleRule = Rect("Title Rule", menu, 0f, .872f, 1f, .872f, 0, 0, 0, 3);
            Paint(titleRule, new Color32(59, 61, 69, 255));
            Paint(Rect("Orange Rule", titleRule, 0f, 0f, 0f, 1f, 0, 0, 132, 0), Accent);
            Label("Title", Rect("Title Bounds", menu, 0f, .754f, 1f, .754f, 0, 0, 0, 214),
                "AR CAR\nSHOWROOM", 109, White, TextAnchor.MiddleLeft, true, .80f);

            var intro = Rect("Model Overview", menu, 0f, .354f, 1f, .354f, 0, -115, 0, 38);
            Label("Model Name", Rect("Name", intro, 0f, .42f, 1f, 1f), "MOTORIX R-01", 66,
                White, TextAnchor.MiddleLeft, true);
            Label("Subtitle", Rect("Subtitle Bounds", intro, 0f, 0f, 1f, .41f),
                "Tampilkan mobil 3D di atas marker.", 36, Muted, TextAnchor.UpperLeft);

            var actions = Rect("Actions", menu, 0f, .06f, 1f, .06f, 0, 0, 0, 316);
            Button("START AR", Rect("Start AR", actions, 0f, 1f, 1f, 1f, 0, -111, 0, 0),
                Accent, Background, 46, navigation.LoadMultiSceneB);
            Button("How to Use", Rect("How to Use", actions, 0f, 1f, .5f, 1f, 0, -218, -11, -128),
                Surface, White, 36, navigation.ShowHowToUse);
            Button("About", Rect("About", actions, .5f, 1f, 1f, 1f, 11, -218, 0, -128),
                Surface, White, 36, navigation.ShowAbout);
            Button("Exit", Rect("Exit", actions, .25f, 0f, .75f, 0f, 0, -2, 0, 80),
                new Color32(16, 17, 20, 230), Muted, 34, navigation.Exit);

            var guide = Modal("How to Use", out RectTransform guideBody);
            var image = Picture("Marker MOTORIX", Rect("Marker Preview", guideBody, .5f, .57f, .5f, .57f,
                -236, -227, 236, 227), marker);
            var markerAspect = image.gameObject.AddComponent<AspectRatioFitter>();
            markerAspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            markerAspect.aspectRatio = (float)marker.width / marker.height;
            Label("Instructions", Rect("Guide Text", guideBody, .04f, .035f, .96f, .31f),
                "1. Cetak marker selebar 16 cm.\n2. Tekan Start AR lalu izinkan akses kamera.\n3. Arahkan kamera ke seluruh marker.", 33,
                White, TextAnchor.UpperLeft, false, 1.28f);

            var about = Modal("About", out RectTransform aboutBody);
            Label("Project", Rect("Project Name", aboutBody, .04f, .69f, .96f, .93f),
                "MOTORIX AR SHOWROOM", 61, White, TextAnchor.MiddleLeft, true);
            Label("Description", Rect("About Text", aboutBody, .04f, .25f, .96f, .68f),
                "Proyek tugas kuliah untuk menjelajahi mobil konsep dalam augmented reality.\n\n" +
                "Dibuat dengan Unity dan Vuforia Engine.", 40, Muted, TextAnchor.UpperLeft);

            navigation.Configure(Fade(), guide, about, menuGroup);
        }

        internal void ArCamera(GameObject imageTarget, Transform car)
        {
            var top = Rect("Camera Header", column, 0f, 1f, 1f, 1f, 0, -158, 0, -40);
            Paint(top, new Color32(16, 17, 20, 240));
            Button("<  Menu", Rect("Back", top, 0f, 0f, 0f, 1f, 0, 0, 215, 0),
                Surface, White, 36, navigation.LoadMultiSceneA);
            Label("Camera Title", Rect("Title Bounds", top, 0f, 0f, 1f, 1f, 242, 0, -25, 0),
                "MOTORIX  /  AR CAMERA", 43, White, TextAnchor.MiddleRight, true);

            RectTransform guide = Rect("Scanner Reticle", column, .5f, .56f, .5f, .56f,
                -275, -275, 275, 275);
            for (int x = 0; x <= 1; x++)
            for (int y = 0; y <= 1; y++)
            {
                Paint(Rect("Horizontal Corner", guide, x, y, x, y,
                    x == 0 ? 0 : -79, y == 0 ? 0 : -7, x == 0 ? 79 : 0, y == 0 ? 7 : 0), Accent);
                Paint(Rect("Vertical Corner", guide, x, y, x, y,
                    x == 0 ? 0 : -7, y == 0 ? 0 : -79, x == 0 ? 7 : 0, y == 0 ? 79 : 0), Accent);
            }

            var bottom = Rect("Camera Controls", column, 0f, 0f, 1f, 0f, 0, 42, 0, 450);
            Paint(bottom, new Color32(16, 17, 20, 246));
            Paint(Rect("Accent Rule", bottom, 0f, 1f, 1f, 1f, 0, -4, 0, 0), Accent);
            Text status = Label("Tracking Status", Rect("Status Bounds", bottom, 0, .78f, 1, .94f, 24, 0, -24, 0),
                "MEMULAI KAMERA", 38, Accent, TextAnchor.MiddleLeft, true);
            Text instructions = Label("Tracking Instructions",
                Rect("Instructions Bounds", bottom, 0, .60f, 1, .79f, 24, 0, -24, 0),
                "Siapkan marker MOTORIX.", 32, Muted, TextAnchor.UpperLeft);

            Label("Car Name", Rect("Car Name Bounds", bottom, 0, .39f, 1, .62f, 24, 0, -24, 0),
                "MOTORIX R-01", 63, White, TextAnchor.MiddleLeft, true);
            Label("Car Details", Rect("Car Details Bounds", bottom, 0, .29f, 1, .42f, 24, 0, -24, 0),
                "Coupé konsep  /  Dua pintu  /  Teal metalik", 33, Muted, TextAnchor.MiddleLeft);

            var tracking = navigation.gameObject.AddComponent<ShowroomTracking>();
            var controls = Rect("Model Controls", bottom, 0, 0, 1, 0, 24, 22, -24, 113);
            var rotate = Button("Putar 45°", Rect("Rotate", controls, 0f, 0f, .4f, 1f, 0, 0, -10, 0),
                Surface, White, 34, tracking.RotateCar);
            var zoomOut = Button("−  Zoom", Rect("Zoom Out", controls, .4f, 0f, .7f, 1f, 0, 0, -10, 0),
                Surface, White, 34, tracking.ZoomOut);
            var zoomIn = Button("+  Zoom", Rect("Zoom In", controls, .7f, 0f, 1f, 1f),
                Surface, White, 34, tracking.ZoomIn);
            tracking.Configure(car, imageTarget, guide.gameObject, status, instructions,
                new[] { rotate, zoomOut, zoomIn });
            navigation.Configure(Fade());
        }

        private void BracketLogo(RectTransform parent)
        {
            RectTransform icon = Rect("Logo Mark", parent, 0f, .5f, 0f, .5f, 0, -30, 82, 30);
            for (int i = 0; i < 3; i++)
            {
                var slash = Rect("Logo Slash", icon, 0f, 0f, 0f, 1f, 10 + 23 * i, 0, 26 + 23 * i, 0);
                slash.localEulerAngles = new Vector3(0, 0, -21);
                Paint(slash, Accent);
            }
            Label("Wordmark", Rect("Wordmark Bounds", parent, 0f, 0f, 1f, 1f, 100, 0, 0, 0),
                "MOTORIX", 79, White, TextAnchor.MiddleLeft, true);
        }

        private GameObject Modal(string title, out RectTransform inner)
        {
            var backdrop = Panel(title + " Overlay", safeArea, new Color32(10, 11, 13, 231));
            backdrop.raycastTarget = true;
            RectTransform card = Rect("Dialog", backdrop.rectTransform, .5f, .5f, .5f, .5f, -448, -556, 448, 556);
            Paint(card, Surface);
            Paint(Rect("Accent Rule", card, 0f, 1f, 1f, 1f, 0, -5, 0, 0), Accent);
            Label("Dialog Title", Rect("Heading Bounds", card, 0, 1, 1, 1, 41, -151, -41, -31),
                title, 73, White, TextAnchor.MiddleLeft, true);
            inner = Rect("Dialog Body", card, 0f, 0f, 1f, 1f, 35, 145, -35, -151);
            Button("Tutup", Rect("Close", card, 0f, 0f, 1f, 0f, 40, 39, -40, 129),
                Accent, Background, 38, navigation.ClosePanels);
            backdrop.gameObject.SetActive(false);
            return backdrop.gameObject;
        }

        private CanvasGroup Fade()
        {
            Image overlay = Panel("Scene Transition", canvas, Background);
            overlay.raycastTarget = true;
            return overlay.gameObject.AddComponent<CanvasGroup>();
        }

        private static Font LoadFont(string name) =>
            AssetDatabase.LoadAssetAtPath<Font>($"Assets/Motorix/Art/Fonts/{name}.ttf") ??
            Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        private static RectTransform Rect(string name, Transform parent, float x0 = 0f, float y0 = 0f,
            float x1 = 1f, float y1 = 1f, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(x0, y0);
            rect.anchorMax = new Vector2(x1, y1);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(right, top);
            return rect;
        }

        private static Image Panel(string name, Transform root, Color color) => Paint(Rect(name, root), color);

        private static Image Paint(RectTransform rect, Color color)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static RawImage Picture(string name, Transform root, Texture texture)
        {
            var image = Rect(name, root).gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            return image;
        }

        private Text Label(string name, RectTransform rect, string value, int size, Color color,
            TextAnchor align, bool heading = false, float leading = 1f)
        {
            var text = Rect(name, rect).gameObject.AddComponent<Text>();
            text.font = heading ? display : body;
            text.fontSize = size;
            text.lineSpacing = leading;
            text.text = value;
            text.color = color;
            text.alignment = align;
            text.raycastTarget = false;
            return text;
        }

        private Button Button(string label, RectTransform rect, Color fill, Color textColor, int size,
            UnityAction action)
        {
            Image background = Paint(rect, fill);
            background.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var colors = button.colors;
            colors.highlightedColor = new Color(.9f, .9f, .9f);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = new Color(.72f, .72f, .72f);
            colors.disabledColor = new Color(.42f, .42f, .42f);
            colors.fadeDuration = .12f;
            button.colors = colors;
            Label("Label", rect, label, size, textColor, TextAnchor.MiddleCenter, true);
            UnityEventTools.AddPersistentListener(button.onClick, action);
            return button;
        }

        private static void Gradient(string name, Transform parent, float y0, float y1, Color tint, bool darkAtBottom)
        {
            var image = Rect(name, parent, 0f, y0, 1f, y1).gameObject.AddComponent<RawImage>();
            image.texture = AssetDatabase.LoadAssetAtPath<Texture2D>(ProjectGenerator.FadeTexture);
            image.uvRect = darkAtBottom ? new Rect(0, 0, 1, 1) : new Rect(0, 1, 1, -1);
            image.color = tint;
            image.raycastTarget = false;
        }
    }
}

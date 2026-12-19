using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Overworld.EditorTools
{
    /// <summary>
    /// Builds the phone controls: a joystick on the left, attack/heavy/dodge and powers on the right,
    /// menus at the top, and a full-screen "turn your phone sideways" prompt. Each button is an Input System
    /// on-screen control that presses the same key or gamepad button the PC controls use.
    /// </summary>
    public static class TouchUIBuilder
    {
        static Font font;
        static Sprite circle, ring;

        public static TouchControls Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            circle = PlaceholderArt.Sprite("UI/circle.png");
            ring = PlaceholderArt.Sprite("UI/ring.png");

            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                var module = es.AddComponent<InputSystemUIInputModule>();
                module.AssignDefaultActions(); // without actions the on-screen joystick and buttons get no touches
            }

            var canvasGO = new GameObject("Touch Controls");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 1f;
            canvasGO.AddComponent<GraphicRaycaster>();
            var touch = canvasGO.AddComponent<TouchControls>();

            var root = Panel(canvasGO.transform, "Controls");
            touch.controlsRoot = root.gameObject;

            // Joystick (bottom-left)
            var stickBase = Img(root, "Stick Base", ring, new Color(1, 1, 1, 0.35f), Corner.BottomLeft, new Vector2(180, 180), 240);
            stickBase.raycastTarget = false;
            var knob = Img(stickBase.transform, "Stick", circle, new Color(1, 1, 1, 0.55f), Corner.Center, Vector2.zero, 110);
            var stick = knob.gameObject.AddComponent<OnScreenStick>();
            stick.movementRange = 80;
            stick.controlPath = "<Gamepad>/leftStick";

            // Combat cluster (bottom-right)
            Button(root, "Attack", "<Gamepad>/buttonSouth", Corner.BottomRight, new Vector2(-140, 140), 150, new Color(1f, 0.45f, 0.45f, 0.55f));
            Button(root, "Heavy", "<Gamepad>/buttonWest", Corner.BottomRight, new Vector2(-310, 95), 100, new Color(1f, 0.6f, 0.3f, 0.5f));
            Button(root, "Dodge", "<Gamepad>/buttonEast", Corner.BottomRight, new Vector2(-120, 310), 100, new Color(0.4f, 1f, 0.5f, 0.5f));
            Button(root, "Q", "<Gamepad>/leftShoulder", Corner.BottomRight, new Vector2(-290, 235), 84, new Color(0.5f, 0.8f, 1f, 0.5f));
            Button(root, "E", "<Gamepad>/rightShoulder", Corner.BottomRight, new Vector2(-250, 350), 84, new Color(0.7f, 0.6f, 1f, 0.5f));
            Button(root, "Use", "<Gamepad>/buttonNorth", Corner.BottomRight, new Vector2(-420, 215), 80, new Color(1f, 1f, 1f, 0.4f));
            Button(root, "Ult", "<Keyboard>/5", Corner.BottomRight, new Vector2(-440, 90), 84, new Color(1f, 0.4f, 0.8f, 0.55f));
            for (int i = 0; i < 4; i++)
                Button(root, (i + 1).ToString(), "<Keyboard>/" + (i + 1), Corner.BottomRight, new Vector2(-80 - i * 95, 460), 80, new Color(0.8f, 0.75f, 1f, 0.45f));

            // Consumables (left, above the joystick)
            Button(root, "HP", "<Keyboard>/z", Corner.BottomLeft, new Vector2(70, 400), 72, new Color(1f, 0.4f, 0.4f, 0.4f));
            Button(root, "Fury", "<Keyboard>/x", Corner.BottomLeft, new Vector2(155, 430), 72, new Color(1f, 0.7f, 0.3f, 0.4f));
            Button(root, "Tonic", "<Keyboard>/c", Corner.BottomLeft, new Vector2(240, 400), 72, new Color(0.6f, 0.6f, 1f, 0.4f));

            // Menus (top centre, clear of the HUD text)
            Button(root, "Menu", "<Keyboard>/tab", Corner.TopCenter, new Vector2(-50, -45), 70, new Color(1f, 1f, 1f, 0.35f));
            Button(root, "Lvl", "<Keyboard>/l", Corner.TopCenter, new Vector2(40, -45), 70, new Color(1f, 1f, 1f, 0.35f));

            // Portrait prompt
            var prompt = Panel(canvasGO.transform, "Rotate Prompt");
            var bg = prompt.gameObject.AddComponent<Image>();
            bg.color = new Color(0.06f, 0.05f, 0.09f, 1f);
            Label(prompt, "Turn your phone sideways to play", 40);
            prompt.gameObject.SetActive(false);
            touch.rotatePrompt = prompt.gameObject;

            return touch;
        }

        enum Corner { BottomLeft, BottomRight, TopCenter, Center }

        static RectTransform Panel(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return rt;
        }

        static Image Img(Transform parent, string name, Sprite sprite, Color color, Corner corner, Vector2 pos, float size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            Vector2 a = corner == Corner.BottomLeft ? new Vector2(0, 0) : corner == Corner.BottomRight ? new Vector2(1, 0)
                      : corner == Corner.TopCenter ? new Vector2(0.5f, 1) : new Vector2(0.5f, 0.5f);
            rt.anchorMin = a; rt.anchorMax = a;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(size, size);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            return img;
        }

        static void Button(Transform parent, string label, string controlPath, Corner corner, Vector2 pos, float size, Color color)
        {
            var img = Img(parent, "Button " + label, circle, color, corner, pos, size);
            var b = img.gameObject.AddComponent<OnScreenButton>();
            b.controlPath = controlPath;
            Label((RectTransform)img.transform, label, Mathf.RoundToInt(size * 0.28f));
        }

        static void Label(RectTransform parent, string text, int fontSize)
        {
            var go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var t = go.AddComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.raycastTarget = false;
        }
    }
}

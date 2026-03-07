using System.IO;
using System.Reflection;
using PoxAndCrown.Runtime.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace PoxAndCrown.Editor
{
    public static class RuntimeHudPrefabBuilder
    {
        private const string ResourcesFolder = "Assets/Resources";
        private const string UiFolder = "Assets/Resources/UI";
        private const string SkinFolder = "Assets/Resources/UI/HudSkin";
        private const string PrefabPath = "Assets/Resources/UI/RuntimeHudRoot.prefab";
        private const int PixelsPerUnit = 100;

        [MenuItem("PoxAndCrown/UI/BP-UI HUD 생성")]
        public static void GenerateRuntimeHud()
        {
            EnsureFolder("Assets", "Resources");
            EnsureFolder(ResourcesFolder, "UI");
            EnsureFolder(UiFolder, "HudSkin");

            Sprite parchmentSprite = CreateSpriteTexture(Path.Combine(SkinFolder, "HudParchment.png").Replace("\\", "/"), 96, 96, new Vector4(18f, 18f, 18f, 18f), SampleParchmentPixel);
            Sprite woodSprite = CreateSpriteTexture(Path.Combine(SkinFolder, "HudWood.png").Replace("\\", "/"), 96, 32, new Vector4(12f, 12f, 12f, 12f), SampleWoodPixel);
            Sprite buttonSprite = CreateSpriteTexture(Path.Combine(SkinFolder, "HudButton.png").Replace("\\", "/"), 96, 40, new Vector4(14f, 14f, 14f, 14f), SampleButtonPixel);
            Sprite activeButtonSprite = CreateSpriteTexture(Path.Combine(SkinFolder, "HudButtonActive.png").Replace("\\", "/"), 96, 40, new Vector4(14f, 14f, 14f, 14f), SampleActiveButtonPixel);

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject root = new GameObject("RuntimeHudRoot", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(RuntimeHudPresenter));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            RuntimeHudPresenter presenter = root.GetComponent<RuntimeHudPresenter>();
            SetPrivateField(presenter, "_autoBuildUi", false);

            Image backdrop = CreateImage("Backdrop", root.transform, null, new Color(0.07f, 0.05f, 0.04f, 0.45f));
            StretchToFullScreen(backdrop.rectTransform);

            Image statusRibbon = CreateImage("StatusRibbon", root.transform, woodSprite, Color.white);
            SetRect(statusRibbon.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -16f), new Vector2(-48f, 84f));

            Text weekText = CreateText("WeekText", statusRibbon.transform, font, 24, new Color(0.95f, 0.90f, 0.79f), TextAnchor.MiddleLeft);
            SetRect(weekText.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(28f, 0f), new Vector2(220f, 28f));
            Text hdlText = CreateText("HdlText", statusRibbon.transform, font, 22, new Color(0.95f, 0.90f, 0.79f), TextAnchor.MiddleCenter);
            SetRect(hdlText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 28f));
            Text eventText = CreateText("EventText", statusRibbon.transform, font, 22, new Color(0.95f, 0.90f, 0.79f), TextAnchor.MiddleRight);
            SetRect(eventText.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-220f, 0f), new Vector2(320f, 28f));
            Button nextWeekButton = CreateButton("다음 주 진행", statusRibbon.transform, font, activeButtonSprite, Vector2.zero, new Vector2(180f, 40f));
            SetRect(nextWeekButton.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-28f, 0f), new Vector2(180f, 40f));

            Image provincePanel = CreateImage("ProvincePanel", root.transform, parchmentSprite, Color.white);
            SetRect(provincePanel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -116f), new Vector2(420f, 900f));
            Image provinceHeader = CreateImage("ProvinceHeader", provincePanel.transform, woodSprite, Color.white);
            SetRect(provinceHeader.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(-20f, 64f));
            Text provinceTitle = CreateText("ProvinceTitle", provinceHeader.transform, font, 22, new Color(0.96f, 0.90f, 0.78f), TextAnchor.MiddleCenter);
            provinceTitle.text = "영지 장부";
            StretchToParent(provinceTitle.rectTransform, 20f, 20f, 12f, 12f);
            Text tooltipText = CreateText("TooltipText", provincePanel.transform, font, 18, new Color(0.17f, 0.12f, 0.08f), TextAnchor.UpperLeft);
            SetRect(tooltipText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(22f, -88f), new Vector2(-44f, 780f));
            tooltipText.horizontalOverflow = HorizontalWrapMode.Wrap;
            tooltipText.verticalOverflow = VerticalWrapMode.Truncate;
            tooltipText.supportRichText = true;

            Image commandPanel = CreateImage("CommandPanel", root.transform, parchmentSprite, Color.white);
            SetRect(commandPanel.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -116f), new Vector2(480f, 900f));
            Image commandHeader = CreateImage("CommandHeader", commandPanel.transform, woodSprite, Color.white);
            SetRect(commandHeader.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(-20f, 64f));
            Text commandTitle = CreateText("CommandTitle", commandHeader.transform, font, 22, new Color(0.96f, 0.90f, 0.78f), TextAnchor.MiddleCenter);
            commandTitle.text = "의회 장부";
            StretchToParent(commandTitle.rectTransform, 20f, 20f, 12f, 12f);

            Button riskButton = CreateButton("위험도", commandPanel.transform, font, buttonSprite, new Vector2(24f, -88f), new Vector2(132f, 42f));
            Button capacityButton = CreateButton("수용력", commandPanel.transform, font, buttonSprite, new Vector2(170f, -88f), new Vector2(132f, 42f));
            Button estimatedButton = CreateButton("추정감염", commandPanel.transform, font, buttonSprite, new Vector2(316f, -88f), new Vector2(132f, 42f));
            Button transmissionButton = CreateButton("전염경로", commandPanel.transform, font, buttonSprite, new Vector2(24f, -138f), new Vector2(132f, 42f));
            Button complianceButton = CreateButton("순응/치안", commandPanel.transform, font, buttonSprite, new Vector2(170f, -138f), new Vector2(132f, 42f));
            Button economicButton = CreateButton("경제타격", commandPanel.transform, font, buttonSprite, new Vector2(316f, -138f), new Vector2(132f, 42f));

            Image lawPanel = CreateImage("LawPanel", commandPanel.transform, woodSprite, new Color(0.72f, 0.61f, 0.46f, 0.95f));
            SetRect(lawPanel.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(24f, -198f), new Vector2(-48f, 182f));
            Text lawTitle = CreateText("LawTitle", lawPanel.transform, font, 18, new Color(0.17f, 0.12f, 0.08f), TextAnchor.UpperLeft);
            lawTitle.text = "법안 선택";
            SetRect(lawTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(16f, -16f), new Vector2(-32f, 22f));
            Text lawSelectionText = CreateText("LawSelectionText", lawPanel.transform, font, 17, new Color(0.14f, 0.10f, 0.06f), TextAnchor.UpperLeft);
            SetRect(lawSelectionText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(16f, -48f), new Vector2(-32f, 86f));
            lawSelectionText.horizontalOverflow = HorizontalWrapMode.Wrap;
            lawSelectionText.verticalOverflow = VerticalWrapMode.Truncate;
            Button prevLawButton = CreateButton("이전", lawPanel.transform, font, buttonSprite, new Vector2(16f, -138f), new Vector2(116f, 32f));
            Button nextLawButton = CreateButton("다음", lawPanel.transform, font, buttonSprite, new Vector2(148f, -138f), new Vector2(116f, 32f));
            Button activateLawButton = CreateButton("집행", lawPanel.transform, font, activeButtonSprite, new Vector2(280f, -138f), new Vector2(152f, 32f));

            Image activeLawsPanel = CreateImage("ActiveLawsPanel", commandPanel.transform, parchmentSprite, Color.white);
            SetRect(activeLawsPanel.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(24f, -392f), new Vector2(-48f, 110f));
            Text activeLawsText = CreateText("ActiveLawsText", activeLawsPanel.transform, font, 16, new Color(0.14f, 0.10f, 0.06f), TextAnchor.UpperLeft);
            StretchToParent(activeLawsText.rectTransform, 16f, 16f, 14f, 14f);
            activeLawsText.horizontalOverflow = HorizontalWrapMode.Wrap;
            activeLawsText.verticalOverflow = VerticalWrapMode.Truncate;

            Image actionPanel = CreateImage("ActionPanel", commandPanel.transform, woodSprite, new Color(0.73f, 0.60f, 0.46f, 0.98f));
            SetRect(actionPanel.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(24f, -514f), new Vector2(-48f, 72f));
            Text actionTitle = CreateText("ActionTitle", actionPanel.transform, font, 16, new Color(0.17f, 0.12f, 0.08f), TextAnchor.UpperLeft);
            actionTitle.text = "최근 행동 결과";
            SetRect(actionTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(16f, -12f), new Vector2(-32f, 18f));
            Text actionFeedbackText = CreateText("ActionFeedbackText", actionPanel.transform, font, 16, new Color(0.14f, 0.10f, 0.06f), TextAnchor.UpperLeft);
            SetRect(actionFeedbackText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(16f, -34f), new Vector2(-32f, 28f));
            actionFeedbackText.horizontalOverflow = HorizontalWrapMode.Wrap;
            actionFeedbackText.verticalOverflow = VerticalWrapMode.Truncate;

            Image weekPanel = CreateImage("WeekOutcomePanel", commandPanel.transform, parchmentSprite, Color.white);
            SetRect(weekPanel.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(24f, -596f), new Vector2(-48f, 116f));
            Text weekTitle = CreateText("WeekTitle", weekPanel.transform, font, 16, new Color(0.17f, 0.12f, 0.08f), TextAnchor.UpperLeft);
            weekTitle.text = "주간 요약";
            SetRect(weekTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(16f, -12f), new Vector2(-32f, 18f));
            Text weekOutcomeText = CreateText("WeekOutcomeText", weekPanel.transform, font, 16, new Color(0.14f, 0.10f, 0.06f), TextAnchor.UpperLeft);
            SetRect(weekOutcomeText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(16f, -34f), new Vector2(-32f, 68f));
            weekOutcomeText.horizontalOverflow = HorizontalWrapMode.Wrap;
            weekOutcomeText.verticalOverflow = VerticalWrapMode.Truncate;

            Image choicePanel = CreateImage("ChoicePanel", commandPanel.transform, woodSprite, new Color(0.73f, 0.60f, 0.46f, 0.98f));
            SetRect(choicePanel.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(24f, -722f), new Vector2(-48f, 154f));
            Text choiceTitle = CreateText("ChoiceTitle", choicePanel.transform, font, 16, new Color(0.17f, 0.12f, 0.08f), TextAnchor.UpperLeft);
            choiceTitle.text = "이벤트 선택지";
            SetRect(choiceTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(16f, -12f), new Vector2(-32f, 18f));
            GameObject choiceContainerObject = CreateUiObject("ChoiceContainer", choicePanel.transform);
            RectTransform choiceContainer = choiceContainerObject.GetComponent<RectTransform>();
            SetRect(choiceContainer, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(16f, -38f), new Vector2(-32f, 104f));
            Button choiceButtonTemplate = CreateButton("선택지 템플릿", choiceContainer, font, buttonSprite, new Vector2(0f, 0f), new Vector2(400f, 72f));
            Text choiceLabel = choiceButtonTemplate.GetComponentInChildren<Text>(true);
            choiceLabel.alignment = TextAnchor.UpperLeft;
            choiceLabel.fontSize = 15;
            choiceLabel.horizontalOverflow = HorizontalWrapMode.Wrap;
            choiceLabel.verticalOverflow = VerticalWrapMode.Truncate;
            choiceLabel.rectTransform.anchorMin = new Vector2(0f, 0f);
            choiceLabel.rectTransform.anchorMax = new Vector2(1f, 1f);
            choiceLabel.rectTransform.offsetMin = new Vector2(14f, 10f);
            choiceLabel.rectTransform.offsetMax = new Vector2(-14f, -10f);

            SetPrivateField(presenter, "_weekText", weekText);
            SetPrivateField(presenter, "_hdlText", hdlText);
            SetPrivateField(presenter, "_eventText", eventText);
            SetPrivateField(presenter, "_actionFeedbackText", actionFeedbackText);
            SetPrivateField(presenter, "_lawSelectionText", lawSelectionText);
            SetPrivateField(presenter, "_activeLawsText", activeLawsText);
            SetPrivateField(presenter, "_weekOutcomeText", weekOutcomeText);
            SetPrivateField(presenter, "_tooltipText", tooltipText);
            SetPrivateField(presenter, "_nextWeekButton", nextWeekButton);
            SetPrivateField(presenter, "_riskModeButton", riskButton);
            SetPrivateField(presenter, "_capacityModeButton", capacityButton);
            SetPrivateField(presenter, "_estimatedCasesModeButton", estimatedButton);
            SetPrivateField(presenter, "_transmissionRouteModeButton", transmissionButton);
            SetPrivateField(presenter, "_complianceOrderModeButton", complianceButton);
            SetPrivateField(presenter, "_economicImpactModeButton", economicButton);
            SetPrivateField(presenter, "_prevLawButton", prevLawButton);
            SetPrivateField(presenter, "_nextLawButton", nextLawButton);
            SetPrivateField(presenter, "_activateLawButton", activateLawButton);
            SetPrivateField(presenter, "_choiceContainer", choiceContainer);
            SetPrivateField(presenter, "_choiceButtonTemplate", choiceButtonTemplate);

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("런타임 HUD 프리팹 생성이 완료되었습니다.");
        }

        private static void EnsureFolder(string parentPath, string folderName)
        {
            string fullPath = $"{parentPath}/{folderName}";
            if (AssetDatabase.IsValidFolder(fullPath))
            {
                return;
            }

            AssetDatabase.CreateFolder(parentPath, folderName);
        }

        private static Sprite CreateSpriteTexture(string assetPath, int width, int height, Vector4 border, System.Func<int, int, Color32> sampler)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            Color32[] pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    pixels[(y * width) + x] = sampler(x, y);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            File.WriteAllBytes(assetPath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.spriteBorder = border;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static Color32 SampleParchmentPixel(int x, int y)
        {
            float nx = x / 95f;
            float ny = y / 95f;
            float edge = Mathf.Min(Mathf.Min(nx, 1f - nx), Mathf.Min(ny, 1f - ny));
            float edgeDarken = Mathf.InverseLerp(0f, 0.18f, edge);
            float noise = Mathf.PerlinNoise((x + 11f) * 0.12f, (y + 7f) * 0.12f);
            Color baseColor = new Color(0.87f, 0.80f, 0.67f);
            Color stain = new Color(0.68f, 0.55f, 0.36f);
            Color mixed = Color.Lerp(stain, baseColor, Mathf.Clamp01(0.35f + (noise * 0.65f)));
            mixed *= Mathf.Lerp(0.72f, 1f, edgeDarken);
            return mixed;
        }

        private static Color32 SampleWoodPixel(int x, int y)
        {
            float grain = Mathf.PerlinNoise((x + 3f) * 0.18f, y * 0.05f);
            Color dark = new Color(0.25f, 0.16f, 0.10f);
            Color light = new Color(0.38f, 0.24f, 0.15f);
            return Color.Lerp(dark, light, grain * 0.8f);
        }

        private static Color32 SampleButtonPixel(int x, int y)
        {
            float edge = Mathf.Min(Mathf.Min(x / 95f, (95f - x) / 95f), Mathf.Min(y / 39f, (39f - y) / 39f));
            Color fill = new Color(0.80f, 0.70f, 0.54f);
            Color border = new Color(0.30f, 0.20f, 0.12f);
            return Color.Lerp(border, fill, Mathf.Clamp01(edge * 10f));
        }

        private static Color32 SampleActiveButtonPixel(int x, int y)
        {
            float edge = Mathf.Min(Mathf.Min(x / 95f, (95f - x) / 95f), Mathf.Min(y / 39f, (39f - y) / 39f));
            Color fill = new Color(0.50f, 0.15f, 0.13f);
            Color border = new Color(0.20f, 0.09f, 0.08f);
            return Color.Lerp(border, fill, Mathf.Clamp01(edge * 10f));
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color)
        {
            GameObject gameObject = CreateUiObject(name, parent);
            Image image = gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = sprite == null ? Image.Type.Simple : Image.Type.Sliced;
            image.color = color;
            return image;
        }

        private static Button CreateButton(string name, Transform parent, Font font, Sprite sprite, Vector2 anchoredPosition, Vector2 size)
        {
            Image image = CreateImage(name, parent, sprite, Color.white);
            RectTransform rect = image.rectTransform;
            SetRect(rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), anchoredPosition, size);
            Button button = image.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.93f, 0.82f, 1f);
            colors.pressedColor = new Color(0.88f, 0.82f, 0.72f, 1f);
            colors.disabledColor = new Color(0.65f, 0.62f, 0.58f, 0.7f);
            button.colors = colors;

            Text label = CreateText("Label", button.transform, font, 16, new Color(0.14f, 0.10f, 0.06f), TextAnchor.MiddleCenter);
            StretchToParent(label.rectTransform, 12f, 12f, 8f, 8f);
            label.text = name;
            return button;
        }

        private static Text CreateText(string name, Transform parent, Font font, int fontSize, Color color, TextAnchor anchor)
        {
            GameObject gameObject = CreateUiObject(name, parent);
            Text text = gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.text = string.Empty;
            return text;
        }

        private static GameObject CreateUiObject(string name, Transform parent)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform));
            gameObject.transform.SetParent(parent, false);
            return gameObject;
        }

        private static void StretchToFullScreen(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void StretchToParent(RectTransform rect, float left, float right, float top, float bottom)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
        }

        private static void SetPrivateField<T>(object target, string fieldName, T value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}

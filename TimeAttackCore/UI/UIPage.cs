using GTFO.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TimeAttackCore.UI;

internal class UIPage
{
    public static UIPage Instance;

    public const string CANVAS_OBJ_IDENTIFIER = "TimeAttackCoreUICanvas";
    public Dictionary<string, GameObject> spawnedItems = [];
    private GameObject canvasObject;
    private GameObject panelObject;
    private TMP_FontAsset font;

    public static void Initialize()
    {
        Instance = new UIPage();
        Instance.font = MainMenuGuiLayer.Current.PageLoadout.m_discordButton.m_texts[0].font;

    }

    public UIPage()
    {
        canvasObject = new GameObject(CANVAS_OBJ_IDENTIFIER);
        GameObject.DontDestroyOnLoad(canvasObject);
        canvasObject.hideFlags = HideFlags.HideAndDontSave;
        
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<GraphicRaycaster>();

        CanvasScaler canvasScaler = canvasObject.AddComponent<CanvasScaler>();
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; 
        canvasScaler.referenceResolution = new Vector2(2560, 1440);
        canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        canvasScaler.matchWidthOrHeight = 0.5f;

        panelObject = new GameObject("Panel");
        RectTransform panelRectTransform = panelObject.AddComponent<RectTransform>();
        panelRectTransform.sizeDelta = new Vector2(2560, 1440);
        panelRectTransform.SetParent(canvasObject.transform, false);
    }

    public GameObject GetPanel()
    {
        return panelObject;
    }

    public TextMeshProUGUI AddText(
        GameObject parent,
        string name, 
        string text,
        Vector2 position,
        Vector2 size,
        Color color, 
        int fontSize = 20,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center,
        Color? backgroundColor = null
        )
    {
        GameObject textObject = new GameObject("TextElement");
        TextMeshProUGUI textMesh = textObject.AddComponent<TextMeshProUGUI>();
        textMesh.text = text;
        textMesh.font = Instance.font;
        textMesh.fontSize = fontSize;
        textMesh.m_fontSizeMin = fontSize;
        textMesh.m_maxFontSize = fontSize;
        textMesh.alignment = alignment;
        textMesh.color = color;

        RectTransform transform = textObject.GetComponent<RectTransform>();
        transform.sizeDelta = size;
        transform.anchoredPosition = position;

        if (backgroundColor != null) {
            GameObject bgObj = new GameObject("Background");
            Image bgImage = bgObj.AddComponent<Image>();
            bgImage.color = backgroundColor.Value;

            RectTransform bgRectTransform = bgObj.AddComponent<RectTransform>();
            bgRectTransform.anchoredPosition = position;
            bgRectTransform.sizeDelta = size;
            bgRectTransform.SetParent(parent.transform, false);
            transform.SetParent(bgObj.transform, false);
        } else
        {
            transform.SetParent(parent.transform, false);
        }

        spawnedItems.Add(name, textObject);
        return textMesh;
    }
}

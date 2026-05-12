using UnityEngine;
using UnityEngine.UI;

public class AutoSpawnUI : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoStart()
    {
        GameObject go = new GameObject("AutoSpawnUIMagic");
        go.AddComponent<AutoSpawnUI>();
    }

    private Font vnFont;
    
    void Start()
    {
        // Load font
        vnFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
        if (vnFont == null) vnFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // 1. Tao Canvas doc lap de khong dung cham Canvas cu
        GameObject canvasGO = GameObject.Find("GameUICanvas");
        if (canvasGO == null)
        {
            canvasGO = new GameObject("GameUICanvas", typeof(RectTransform));
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        // 2. Tao Gameplay Controller
        GameObject gcGO = GameObject.Find("Gameplay Controller");
        if (gcGO == null) gcGO = new GameObject("Gameplay Controller");
        var gc = gcGO.GetComponent<GameplayController>();
        if (gc == null) gc = gcGO.AddComponent<GameplayController>();

        // 3. Tao Timer
        GameObject timerGO = GameObject.Find("Timer");
        if (timerGO == null) timerGO = new GameObject("Timer");
        var timer = timerGO.GetComponent<Timer>();
        if (timer == null) timer = timerGO.AddComponent<Timer>();

        // 4. Tao diem Luong
        if (GameObject.Find("ScoreText") == null)
        {
            GameObject scoreGO = CreateUIText("ScoreText", canvasGO.transform,
                "Lương: 0", 32, Color.white, TextAnchor.UpperLeft,
                new Vector2(0, 1), new Vector2(0.3f, 1), new Vector2(0, 1),
                new Vector2(20, -10), new Vector2(300, 50));
            gc.scoreText = scoreGO.GetComponent<Text>();
        }

        // 5. Tao Hien thi Tuoi
        if (GameObject.Find("AgeText") == null)
        {
            CreateUIText("AgeText", canvasGO.transform,
                "Tuổi: 22", 28, Color.white, TextAnchor.UpperRight,
                new Vector2(0.7f, 1), new Vector2(1, 1), new Vector2(1, 1),
                new Vector2(-20, -10), new Vector2(200, 50));
        }

        // 6. Tao Thanh Xuan (Timer Slider)
        if (GameObject.Find("Timer Slider") == null)
        {
            SetupTimerSlider(canvasGO.transform);
        }

        // 7. Tao Game Over Panel
        if (GameObject.Find("GameOverPanel") == null)
        {
            GameObject goPanel = CreateUIPanel("GameOverPanel", canvasGO.transform, new Color(0.1f, 0, 0, 0.9f));
            CreatePanelText("GOTitle", "GAME OVER", goPanel.transform, new Vector2(0, 80), 56, Color.red);
            CreatePanelText("GOMsg", "Ngập trong nợ nần\nMãi mãi ở trọ...", goPanel.transform, new Vector2(0, 0), 28, Color.white);
            goPanel.SetActive(false);
            gc.gameOverPanel = goPanel;
        }

        // 8. Tao Win Panel
        if (GameObject.Find("WinPanel") == null)
        {
            GameObject winPanel = CreateUIPanel("WinPanel", canvasGO.transform, new Color(0, 0.15f, 0, 0.9f));
            CreatePanelText("WinTitle", "AN CƯ LẠC NGHIỆP!", winPanel.transform, new Vector2(0, 80), 56, Color.yellow);
            CreatePanelText("WinMsg", "Gen Z đã mua được nhà!", winPanel.transform, new Vector2(0, 0), 32, Color.white);
            winPanel.SetActive(false);
            gc.winPanel = winPanel;
        }
    }

    GameObject CreateUIText(string name, Transform parent, string text, int size, Color color,
        TextAnchor anchor, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 sd)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<Text>();
        t.font = vnFont; t.fontSize = size; t.fontStyle = FontStyle.Bold; t.color = color;
        t.text = text; t.alignment = anchor;
        var outline = go.AddComponent<Outline>(); outline.effectColor = new Color(0, 0, 0, 0.8f); outline.effectDistance = new Vector2(2, -2);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot;
        rt.anchoredPosition = pos; rt.sizeDelta = sd;
        return go;
    }

    void SetupTimerSlider(Transform parent)
    {
        GameObject sGO = new GameObject("Timer Slider", typeof(RectTransform));
        sGO.transform.SetParent(parent, false);
        var sl = sGO.AddComponent<Slider>();
        RectTransform sRT = sGO.GetComponent<RectTransform>();
        sRT.anchorMin = new Vector2(0.3f, 0.92f); sRT.anchorMax = new Vector2(0.7f, 0.97f);
        sRT.offsetMin = Vector2.zero; sRT.offsetMax = Vector2.zero;

        GameObject bg = new GameObject("Background", typeof(RectTransform));
        bg.transform.SetParent(sGO.transform, false);
        bg.AddComponent<Image>().color = new Color(0.3f, 0.1f, 0.1f);
        RectTransform brt = bg.GetComponent<RectTransform>();
        brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one; brt.sizeDelta = Vector2.zero;

        GameObject fa = new GameObject("Fill Area", typeof(RectTransform));
        fa.transform.SetParent(sGO.transform, false);
        RectTransform fart = fa.GetComponent<RectTransform>();
        fart.anchorMin = Vector2.zero; fart.anchorMax = Vector2.one; fart.sizeDelta = Vector2.zero;

        GameObject f = new GameObject("Fill", typeof(RectTransform));
        f.transform.SetParent(fa.transform, false);
        Image fi = f.AddComponent<Image>(); fi.color = new Color(0.2f, 0.9f, 0.2f);
        RectTransform frt = f.GetComponent<RectTransform>();
        frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.sizeDelta = Vector2.zero;
        sl.fillRect = frt; sl.targetGraphic = fi;

        GameObject lb = new GameObject("TimerLabel", typeof(RectTransform));
        lb.transform.SetParent(parent, false);
        var lt = lb.AddComponent<Text>();
        lt.font = vnFont; lt.fontSize = 20; lt.fontStyle = FontStyle.Bold; lt.color = Color.yellow;
        lt.text = "THANH XUÂN"; lt.alignment = TextAnchor.MiddleCenter;
        RectTransform lrt = lb.GetComponent<RectTransform>();
        lrt.anchorMin = new Vector2(0.3f, 0.97f); lrt.anchorMax = new Vector2(0.7f, 1f);
        lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
    }

    GameObject CreateUIPanel(string name, Transform parent, Color c)
    {
        GameObject p = new GameObject(name, typeof(RectTransform));
        p.transform.SetParent(parent, false); p.AddComponent<Image>().color = c;
        RectTransform rt = p.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
        return p;
    }

    void CreatePanelText(string name, string text, Transform parent, Vector2 pos, int size, Color c)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<Text>();
        t.font = vnFont; t.fontSize = size; t.fontStyle = FontStyle.Bold; t.color = c;
        t.text = text; t.alignment = TextAnchor.MiddleCenter;
        var outline = go.AddComponent<Outline>(); outline.effectColor = new Color(0, 0, 0, 0.8f); outline.effectDistance = new Vector2(3, -3);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(800, 120);
    }
}

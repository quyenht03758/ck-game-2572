using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class AutoSetupFinal : MonoBehaviour
{
    private string savePath = "d:/DH-HoaSen/2572/PT Game/final";
    private int shotNum = 0;
    private GameObject player;
    private Rigidbody2D playerRB;
    private GameplayController gc;
    private Font vnFont;

    IEnumerator Start()
    {
        Debug.Log("=== BAT DAU DEMO GAME: PHAN LO BAN NEN ===");

        // Load font ho tro tieng Viet co dau
        vnFont = Font.CreateDynamicFontFromOSFont("Arial", 32);
        if (vnFont == null)
            vnFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // === LOAD SPRITES ===
        Sprite playerSprite = LoadSprite("Characters/platformChar_idle");
        Sprite enemySprite = LoadSprite("Characters/platformChar_duck");
        Sprite coinSprite = LoadSprite("Items/platformPack_item001");
        Sprite gemSprite = LoadSprite("Items/platformPack_item009");
        Sprite tileGrass = LoadSprite("Tiles/platformPack_tile001");
        Sprite tileDirt = LoadSprite("Tiles/platformPack_tile004");
        Sprite winSprite = LoadSprite("Items/platformPack_item014");
        Sprite fallback = MakeSquareSprite();

        if (playerSprite == null) playerSprite = fallback;
        if (enemySprite == null) enemySprite = fallback;
        if (coinSprite == null) coinSprite = fallback;
        if (winSprite == null) winSprite = fallback;
        if (tileGrass == null) tileGrass = fallback;

        // === CANVAS ===
        GameObject canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null)
        {
            canvasGO = new GameObject("Canvas", typeof(RectTransform));
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
        }
        HideOldUI();

        // === XOA TAT CA OBJECT CU TU SCENE TUAN 12 ===
        // Tim bang tag
        GameObject oldP1 = GameObject.FindWithTag("Player");
        if (oldP1 != null) Destroy(oldP1);
        // Tim bang ten (co the ten khac)
        string[] oldNames = { "Player", "player", "Character", "Char",
            "Gameplay Controller", "GameplayController", "Enemy",
            "Diamond", "Door", "Collectable", "Timer" };
        foreach (string n in oldNames)
        {
            GameObject old = GameObject.Find(n);
            if (old != null) Destroy(old);
        }
        // Tim tat ca object co SpriteRenderer o root (nhan vat cu)
        foreach (GameObject rootObj in UnityEngine.SceneManagement.SceneManager
            .GetActiveScene().GetRootGameObjects())
        {
            if (rootObj.name == "Main Camera" || rootObj.name == "EventSystem"
                || rootObj.name == "Canvas" || rootObj.name == "Directional Light")
                continue;
            // Xoa moi object cu khac (tru Camera, Canvas)
            Destroy(rootObj);
        }

        // === GAMEPLAY CONTROLLER ===
        GameObject gcGO = new GameObject("Gameplay Controller");
        gc = gcGO.AddComponent<GameplayController>();

        // === SCORE TEXT ===
        GameObject scoreGO = CreateUIText("ScoreText", canvasGO.transform,
            "L\u01b0\u01a1ng: 0", 32, Color.white, TextAnchor.UpperLeft,
            new Vector2(0, 1), new Vector2(0.3f, 1), new Vector2(0, 1),
            new Vector2(20, -10), new Vector2(300, 50));
        gc.scoreText = scoreGO.GetComponent<Text>();

        // === TIMER SLIDER ===
        SetupTimerSlider(canvasGO.transform);

        // === AGE TEXT (hien thi tuoi) ===
        GameObject ageGO = CreateUIText("AgeText", canvasGO.transform,
            "Tu\u1ed5i: 22", 28, Color.white, TextAnchor.UpperRight,
            new Vector2(0.7f, 1), new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(-20, -10), new Vector2(200, 50));

        GameObject timerGO = new GameObject("Timer");
        var timerComp = timerGO.AddComponent<Timer>();

        // === PLAYER ===
        player = new GameObject("Player");
        player.transform.position = new Vector3(0, -2, 0);
        player.transform.localScale = new Vector3(1f, 1f, 1);
        var pSR = player.AddComponent<SpriteRenderer>();
        pSR.sprite = playerSprite;
        pSR.sortingOrder = 10;
        player.AddComponent<BoxCollider2D>();
        try { player.tag = "Player"; } catch { }
        var pCtrl = player.AddComponent<PlayerController>();
        playerRB = player.GetComponent<Rigidbody2D>();

        Camera.main.backgroundColor = new Color(0.45f, 0.75f, 0.95f);
        Camera.main.orthographicSize = 7;

        // === BUILD LEVEL ===
        // Ground1: tu -4 den 14 (18 tiles) - sau do la HO VUOC bat buoc dung Moving Platform
        CreateTiledPlatform("Ground1", new Vector3(-4, -4, 0), 18, tileGrass, tileDirt);
        // Ground2: tu 24 den 34 (10 tiles) - ben kia ho
        CreateTiledPlatform("Ground2", new Vector3(24, -4, 0), 10, tileGrass, tileDirt);
        // Ground3: tu 38 den cuoi
        CreateTiledPlatform("Ground3", new Vector3(38, -4, 0), 12, tileGrass, tileDirt);
        CreateSmallPlatform("Plat1", new Vector3(5, -1, 0), 3, tileGrass);
        CreateSmallPlatform("Plat2", new Vector3(28, -1, 0), 3, tileGrass);

        CreateEnemy("CoDat1", new Vector3(6, -3, 0), enemySprite, -3f, 3f, 2f);
        CreateEnemy("CoDat2", new Vector3(30, -3, 0), enemySprite, -2f, 4f, 2.5f);

        // Moving Platform: BAT BUOC de qua ho (tu x=15 sang x=23)
        CreateMovingPlatform("GiaNhaTroiSut", new Vector3(15, -3, 0),
            new Vector3(15, -3, 0), new Vector3(23, -3, 0), tileGrass);

        CreateFallingPlatform("DuAnMa1", new Vector3(35, -2, 0), tileGrass);
        CreateFallingPlatform("DuAnMa2", new Vector3(42, -2, 0), tileGrass);

        float[] coinXs = { -2, 2, 5, 8, 11, 25, 28, 31, 39, 42, 45 };
        for (int i = 0; i < coinXs.Length; i++)
        {
            CreateCollectable("Luong" + i, new Vector3(coinXs[i], -1.5f, 0), coinSprite);
        }

        GameObject winZone = new GameObject("SoDo");
        winZone.transform.position = new Vector3(48, -2.5f, 0);
        winZone.transform.localScale = new Vector3(2.5f, 2.5f, 1);
        var wzSR = winZone.AddComponent<SpriteRenderer>();
        wzSR.sprite = winSprite;
        wzSR.color = new Color(1f, 0.85f, 0.2f);
        wzSR.sortingOrder = 5;
        winZone.AddComponent<BoxCollider2D>().isTrigger = true;
        winZone.AddComponent<WinZone>();

        // Game Over Panel
        GameObject goPanel = CreateUIPanel("GameOverPanel", canvasGO.transform, new Color(0.1f, 0, 0, 0.9f));
        CreatePanelText("GOTitle", "GAME OVER", goPanel.transform, new Vector2(0, 80), 56, Color.red);
        CreatePanelText("GOMsg", "Ng\u1eadp trong n\u1ee3 n\u1ea7n\nM\u00e3i m\u00e3i \u1edf tr\u1ecd...", goPanel.transform, new Vector2(0, 0), 28, Color.white);
        goPanel.SetActive(false);
        gc.gameOverPanel = goPanel;

        // Win Panel
        GameObject winPanel = CreateUIPanel("WinPanel", canvasGO.transform, new Color(0, 0.15f, 0, 0.9f));
        CreatePanelText("WinTitle", "AN C\u01af L\u1ea0C NGHI\u1ec6P!", winPanel.transform, new Vector2(0, 80), 56, Color.yellow);
        CreatePanelText("WinMsg", "Gen Z \u0111\u00e3 mua \u0111\u01b0\u1ee3c nh\u00e0!", winPanel.transform, new Vector2(0, 0), 32, Color.white);
        winPanel.SetActive(false);
        gc.winPanel = winPanel;

        yield return new WaitForSeconds(0.5f);

        // === CHE DO CHOI TAY ===
        // Camera theo doi Player, F12 chup hinh, R restart, M menu
        Debug.Log("=== SCENE SAN SANG! ===");
        Debug.Log("A/D = Di chuyen | Space = Nhay | F12 = Chup hinh | R = Restart");
        StartCoroutine(FollowPlayer());

        /* ============================================================
        // BO COMMENT KHOI NAY DE TU DONG CHUP 15 HINH (2 KICH BAN)
        // ============================================================
        // --- KICH BAN 1: WIN (8 hinh) ---
        Camera.main.orthographicSize = 12; CamTo(15, 0);
        yield return Wait(2f); yield return Shot("01_toan_canh_man_choi.png");
        Camera.main.orthographicSize = 7; CamTo(player.transform.position.x, 0);
        yield return Wait(2f); yield return Shot("02_nhan_vat_xuat_phat.png");
        yield return MovePlayer(5f, 3f); yield return Wait(1f);
        yield return Shot("03_nhat_luong_thang.png");
        yield return JumpPlayer(); yield return MovePlayer(3f, 2f); CamTo(6, 0);
        yield return Wait(1.5f); yield return Shot("04_nhay_tranh_co_dat.png");
        yield return JumpPlayer(); yield return MovePlayer(5f, 2.5f);
        yield return Wait(1f); yield return Shot("05_vuot_qua_diem_tang.png");
        CamTo(17, 0); yield return Wait(2.5f);
        yield return Shot("06_bieu_do_gia_dat.png");
        CamTo(20, 0); yield return Wait(2f);
        yield return Shot("07_du_an_ma.png");
        yield return MovePlayer(15f, 4f); CamTo(44, 0);
        yield return Wait(1.5f); winPanel.SetActive(true);
        yield return Wait(2f); yield return Shot("08_chien_thang.png");
        winPanel.SetActive(false);
        // --- KICH BAN 2: GAME OVER (7 hinh) ---
        player.transform.position = new Vector3(-7, -1, 0);
        CamTo(player.transform.position.x, 0); yield return Wait(1f);
        yield return Wait(1.5f); yield return Shot("09_bat_dau_luot_moi.png");
        yield return MovePlayer(4f, 2.5f); yield return Wait(1f);
        yield return Shot("10_timer_dang_giam.png");
        yield return MovePlayer(4f, 2f); CamTo(6, -1);
        yield return Wait(2f); yield return Shot("11_tiep_can_co_dat.png");
        CamTo(20, 0); yield return Wait(2f);
        yield return Shot("12_dung_tren_du_an_ma.png");
        yield return Wait(2f); yield return Shot("13_du_an_ma_da_sup.png");
        CamTo(player.transform.position.x, 0); yield return Wait(1.5f);
        yield return Shot("14_thanh_xuan_sap_het.png");
        goPanel.SetActive(true); yield return Wait(2.5f);
        yield return Shot("15_game_over.png"); goPanel.SetActive(false);
        #if UNITY_EDITOR
        EditorApplication.isPlaying = false;
        #endif
        ============================================================ */
    }

    void Update()
    {
        // F12: Chup hinh
        if (Input.GetKeyDown(KeyCode.F12))
        {
            shotNum++;
            StartCoroutine(Shot("screenshot_" + shotNum + ".png"));
            Debug.Log("Chup hinh #" + shotNum);
        }
        // R: Restart level
        if (Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
        // M: Ve menu
        if (Input.GetKeyDown(KeyCode.M))
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }
    }

    IEnumerator FollowPlayer()
    {
        while (true)
        {
            if (player != null)
            {
                Vector3 target = new Vector3(player.transform.position.x + 3, 1, -10);
                Camera.main.transform.position = Vector3.Lerp(
                    Camera.main.transform.position, target, Time.deltaTime * 3f);
            }
            yield return null;
        }
    }

    // === SIMULATION HELPERS ===

    IEnumerator MovePlayer(float distance, float duration)
    {
        if (player == null) yield break;
        float elapsed = 0f;
        Vector3 start = player.transform.position;
        Vector3 end = start + new Vector3(distance, 0, 0);

        while (elapsed < duration)
        {
            if (player == null) yield break;
            float t = elapsed / duration;
            player.transform.position = Vector3.Lerp(start, end, t);
            CamTo(player.transform.position.x + 3, 1);
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (player != null)
            player.transform.position = end;
    }

    IEnumerator JumpPlayer()
    {
        if (player == null || playerRB == null) yield break;
        playerRB.linearVelocity = new Vector2(playerRB.linearVelocity.x, 12.5f);
        yield return new WaitForSeconds(0.5f);
    }

    void CamTo(float x, float y)
    {
        Camera.main.transform.position = new Vector3(x, y, -10);
    }

    IEnumerator Wait(float seconds)
    {
        yield return new WaitForSeconds(seconds);
    }

    IEnumerator Shot(string filename)
    {
        shotNum++;
        yield return new WaitForEndOfFrame();
        Texture2D tex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        tex.Apply();
        byte[] bytes = tex.EncodeToPNG();
        Destroy(tex);
        string path = Path.Combine(savePath, filename);
        File.WriteAllBytes(path, bytes);
        Debug.Log("[" + shotNum + "/15] Saved: " + path);
    }

    // === SCENE BUILDING HELPERS ===

    void HideOldUI()
    {
        string[] names = { "Canvas_Menu", "HoanThanhText", "Timer Slider", "GameOverPanel" };
        foreach (var n in names) { var o = GameObject.Find(n); if (o) o.SetActive(false); }
    }

    Sprite LoadSprite(string path)
    {
        #if UNITY_EDITOR
        string fullPath = "Assets/Sprites/" + path + ".png";
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(fullPath);
        if (s != null) return s;
        #endif
        return null;
    }

    void CreateTiledPlatform(string name, Vector3 pos, int w, Sprite top, Sprite fill)
    {
        GameObject p = new GameObject(name);
        p.transform.position = pos;
        Sprite fb = MakeSquareSprite();
        for (int x = 0; x < w; x++)
        {
            MakeTile(p.transform, new Vector3(x, 0, 0), top ?? fb, top == null ? new Color(0.3f, 0.7f, 0.3f) : Color.white);
            MakeTile(p.transform, new Vector3(x, -1, 0), fill ?? fb, fill == null ? new Color(0.4f, 0.25f, 0.1f) : Color.white);
        }
        var c = p.AddComponent<BoxCollider2D>();
        c.offset = new Vector2(w / 2f - 0.5f, -0.5f); c.size = new Vector2(w, 2);
    }

    void CreateSmallPlatform(string name, Vector3 pos, int w, Sprite s)
    {
        GameObject p = new GameObject(name);
        p.transform.position = pos;
        Sprite fb = MakeSquareSprite();
        for (int x = 0; x < w; x++)
            MakeTile(p.transform, new Vector3(x, 0, 0), s ?? fb, s == null ? new Color(0.5f, 0.8f, 0.5f) : Color.white);
        var c = p.AddComponent<BoxCollider2D>();
        c.offset = new Vector2(w / 2f - 0.5f, 0); c.size = new Vector2(w, 1);
    }

    void MakeTile(Transform parent, Vector3 localPos, Sprite sprite, Color color)
    {
        GameObject t = new GameObject("t");
        t.transform.SetParent(parent); t.transform.localPosition = localPos;
        var sr = t.AddComponent<SpriteRenderer>(); sr.sprite = sprite; sr.color = color;
    }

    void CreateEnemy(string name, Vector3 pos, Sprite s, float l, float r, float sp)
    {
        GameObject go = new GameObject(name);
        go.transform.position = pos; go.transform.localScale = new Vector3(1.5f, 1.5f, 1);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s ?? MakeSquareSprite();
        sr.color = s == null ? Color.red : Color.white;
        sr.sortingOrder = 5;
        go.AddComponent<BoxCollider2D>();
        var ep = go.AddComponent<EnemyPatrol>();
        ep.leftLimit = l; ep.rightLimit = r; ep.speed = sp;
    }

    void CreateMovingPlatform(string name, Vector3 pos, Vector3 pA, Vector3 pB, Sprite s)
    {
        GameObject go = new GameObject(name);
        go.transform.position = pos;
        Sprite fb = MakeSquareSprite();
        for (int x = 0; x < 3; x++)
            MakeTile(go.transform, new Vector3(x - 1, 0, 0), s ?? fb, s == null ? new Color(0.2f, 0.6f, 0.8f) : new Color(0.6f, 0.85f, 1f));
        go.AddComponent<BoxCollider2D>().size = new Vector2(3, 1);
        GameObject a = new GameObject(name + "_A"); a.transform.position = pA;
        GameObject b = new GameObject(name + "_B"); b.transform.position = pB;
        var mp = go.AddComponent<MovingPlatform>();
        mp.pointA = a.transform; mp.pointB = b.transform; mp.speed = 1.5f;
    }

    void CreateFallingPlatform(string name, Vector3 pos, Sprite s)
    {
        GameObject go = new GameObject(name);
        go.transform.position = pos;
        Sprite fb = MakeSquareSprite();
        for (int x = 0; x < 3; x++)
            MakeTile(go.transform, new Vector3(x - 1, 0, 0), s ?? fb, s == null ? new Color(0.9f, 0.5f, 0.1f) : new Color(1f, 0.7f, 0.4f));
        go.AddComponent<BoxCollider2D>().size = new Vector2(3, 1);
        go.AddComponent<FallingPlatform>();
    }

    void CreateCollectable(string name, Vector3 pos, Sprite s)
    {
        GameObject go = new GameObject(name);
        go.transform.position = pos; go.transform.localScale = new Vector3(0.8f, 0.8f, 1);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s ?? MakeSquareSprite(); sr.color = s == null ? Color.yellow : Color.white; sr.sortingOrder = 5;
        go.AddComponent<CircleCollider2D>().isTrigger = true;
        go.AddComponent<Collectable>();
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
        t.font = vnFont;
        t.fontSize = size; t.fontStyle = FontStyle.Bold; t.color = c;
        t.text = text; t.alignment = TextAnchor.MiddleCenter;
        
        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.8f);
        outline.effectDistance = new Vector2(3, -3);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(800, 120);
    }

    GameObject CreateUIText(string name, Transform parent, string text, int size, Color color,
        TextAnchor anchor, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 sd)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<Text>();
        t.font = vnFont;
        t.fontSize = size; t.fontStyle = FontStyle.Bold; t.color = color;
        t.text = text; t.alignment = anchor;

        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.8f);
        outline.effectDistance = new Vector2(2, -2);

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
        lt.font = vnFont;
        lt.fontSize = 20; lt.fontStyle = FontStyle.Bold; lt.color = Color.yellow;
        lt.text = "THANH XU\u00c2N"; lt.alignment = TextAnchor.MiddleCenter;
        RectTransform lrt = lb.GetComponent<RectTransform>();
        lrt.anchorMin = new Vector2(0.3f, 0.97f); lrt.anchorMax = new Vector2(0.7f, 1f);
        lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
    }

    Sprite MakeSquareSprite()
    {
        Texture2D tex = new Texture2D(4, 4);
        Color[] c = new Color[16];
        for (int i = 0; i < 16; i++) c[i] = Color.white;
        tex.SetPixels(c); tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
    }
}

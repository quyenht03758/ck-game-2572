using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    private Slider slider;
    private Text ageText;
    private GameObject player;
    public float currentAge = 22f;
    public float maxAge = 60f;
    public float agingSpeed = 0.5f; // 0.5 tuoi moi giay => 76 giay de het
    private bool initialized = false;

    // Canh bao theo moc tuoi
    private bool warned30 = false;
    private bool warned40 = false;
    private bool warned50 = false;

    void Update()
    {
        if (!initialized)
        {
            player = GameObject.Find("Player");
            var sliderObj = GameObject.Find("Timer Slider");
            if (sliderObj != null)
            {
                slider = sliderObj.GetComponent<Slider>();
                if (slider != null)
                {
                    slider.minValue = 0f;
                    slider.maxValue = 1f;
                    slider.value = 0f; // bat dau tu 0 (tre)
                }
            }
            // Tim hoac tao Age Text
            var ageObj = GameObject.Find("AgeText");
            if (ageObj != null) ageText = ageObj.GetComponent<Text>();

            if (player != null && slider != null)
                initialized = true;
            return;
        }

        if (player == null) return;

        if (currentAge < maxAge)
        {
            currentAge += agingSpeed * Time.deltaTime;
            // Slider tang dan (gia di)
            slider.value = (currentAge - 22f) / (maxAge - 22f);

            // Doi mau thanh theo tuoi
            var fill = slider.fillRect?.GetComponent<Image>();
            if (fill != null)
            {
                if (currentAge < 30f) fill.color = new Color(0.2f, 0.9f, 0.2f); // Xanh
                else if (currentAge < 40f) fill.color = new Color(0.9f, 0.9f, 0.2f); // Vang
                else if (currentAge < 50f) fill.color = new Color(0.9f, 0.5f, 0.1f); // Cam
                else fill.color = new Color(0.9f, 0.2f, 0.2f); // Do
            }

            // Hien thi tuoi
            if (ageText != null)
                ageText.text = "Tu\u1ed5i: " + Mathf.FloorToInt(currentAge);

            // Canh bao moc tuoi
            if (currentAge >= 30f && !warned30)
            {
                warned30 = true;
                ShowWarning("Tu\u1ed5i 30 r\u1ed3i! Ch\u01b0a mua \u0111\u01b0\u1ee3c nh\u00e0!");
            }
            if (currentAge >= 40f && !warned40)
            {
                warned40 = true;
                ShowWarning("40 tu\u1ed5i - Kh\u1ee7ng ho\u1ea3ng tu\u1ed5i trung ni\u00ean!");
            }
            if (currentAge >= 50f && !warned50)
            {
                warned50 = true;
                ShowWarning("50 tu\u1ed5i - S\u1eafp v\u1ec1 h\u01b0u r\u1ed3i!");
            }
        }
        else
        {
            // Het tuoi = Game Over
            slider.value = 1f;
            if (ageText != null)
                ageText.text = "Tu\u1ed5i: 60 - V\u1ec1 h\u01b0u!";
            Destroy(player);
            var gcObj = GameObject.Find("Gameplay Controller");
            if (gcObj != null)
                gcObj.GetComponent<GameplayController>().PlayerDie();
        }
    }

    // Giam tuoi khi nhat Luong Thang
    public void ReduceAge(float years)
    {
        currentAge = Mathf.Max(22f, currentAge - years);
    }

    void ShowWarning(string msg)
    {
        Debug.Log("[CANH BAO] " + msg);
        // Hien thi tam thoi tren man hinh
        StartCoroutine(FlashWarning(msg));
    }

    System.Collections.IEnumerator FlashWarning(string msg)
    {
        var canvas = GameObject.Find("Canvas");
        if (canvas == null) yield break;

        var go = new GameObject("Warning", typeof(RectTransform));
        go.transform.SetParent(canvas.transform, false);
        var txt = go.AddComponent<Text>();
        txt.font = Font.CreateDynamicFontFromOSFont("Arial", 36);
        txt.fontSize = 36;
        txt.fontStyle = FontStyle.Bold;
        txt.color = Color.red;
        txt.text = msg;
        txt.alignment = TextAnchor.MiddleCenter;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2, 2);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.1f, 0.4f);
        rt.anchorMax = new Vector2(0.9f, 0.6f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        yield return new WaitForSeconds(2f);
        Destroy(go);
    }
}

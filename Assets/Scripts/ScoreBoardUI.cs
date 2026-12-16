using UnityEngine;
using UnityEngine.UI;

// Maç takip sahasının üstündeki skor tabelası: solda ev sahibi (mavi), ortada skor ve süre, sağda rakip (kırmızı).
// Arayüz kodla kurulur; skor ve kalan süre MatchTurnManager'dan okunur.
public class ScoreBoardUI : MonoBehaviour
{
    public string homeName = "SEN";
    public string awayName = "RAKİP";

    static readonly Color Silver = new Color(0.86f, 0.88f, 0.92f, 1f);
    static readonly Color HomeColor = new Color(0.10f, 0.32f, 0.95f, 1f);
    static readonly Color AwayColor = new Color(0.90f, 0.08f, 0.10f, 1f);
    static readonly Color CenterColor = new Color(0.20f, 0.10f, 0.42f, 1f);
    static readonly Color HomeLine = new Color(0.95f, 0.15f, 0.20f, 1f);
    static readonly Color AwayLine = new Color(0.20f, 0.50f, 1f, 1f);

    MatchTurnManager manager;
    Font font;
    Text homeScore, awayScore, timeText, homeText, awayText;
    Image homePanel, awayPanel;
    public UIArt art;   // panel sprite'ları

    void Awake() => Build();

    public void Build()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
        }
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Yan paneller: gümüş çerçeve + renkli degrade
        var left = Framed("Home", new Vector2(0f, 0.08f), new Vector2(0.40f, 0.92f), HomeColor, art != null ? art.boardPanel : null);
        var right = Framed("Away", new Vector2(0.60f, 0.08f), new Vector2(1f, 0.92f), AwayColor, art != null ? art.boardPanel : null);

        homePanel = left.GetComponent<Image>();
        awayPanel = right.GetComponent<Image>();

        homeText = MakeText(left, "Name", homeName, 34, new Vector2(0.08f, 0.28f), new Vector2(0.73f, 1f));
        awayText = MakeText(right, "Name", awayName, 34, new Vector2(0.27f, 0.28f), new Vector2(0.92f, 1f));
        Bar(left, "Line", new Vector2(0.14f, 0.12f), new Vector2(0.80f, 0.22f), HomeLine);
        Bar(right, "Line", new Vector2(0.20f, 0.12f), new Vector2(0.86f, 0.22f), AwayLine);

        // Orta: skor ve süre (yanların üstünde, aşağı doğru daralan)
        var center = Framed("Center", new Vector2(0.30f, 0f), new Vector2(0.70f, 1f), CenterColor, art != null ? art.boardCenter : null);
        homeScore = MakeText(center, "HomeScore", "0", 40, new Vector2(0.06f, 0f), new Vector2(0.28f, 1f));
        timeText = MakeText(center, "Time", "00:00", 40, new Vector2(0.28f, 0f), new Vector2(0.72f, 1f));
        awayScore = MakeText(center, "AwayScore", "0", 40, new Vector2(0.72f, 0f), new Vector2(0.94f, 1f));

        Refresh();
    }

    public void SetTeams(TeamData home, TeamData away)
    {
        homeName = home.teamName;
        awayName = away.teamName;
        homePanel.color = home.color;
        awayPanel.color = away.color;
        Refresh();
    }

    void Update()
    {
        if (manager == null) manager = FindAnyObjectByType<MatchTurnManager>();
        Refresh();
    }

    void Refresh()
    {
        if (timeText == null) return;
        homeText.text = homeName;
        awayText.text = awayName;
        // maç dakikası 00:00 → 45:00 (devre arası) → 90:00
        timeText.text = manager != null ? manager.GameClockText : "00:00";
        // her devrenin son 5 dakikası: süre kırmızı yanıp söner
        bool urgent = false;
        if (manager != null && !manager.TimeUp && !manager.HalfTimePending)
        {
            float halfEnd = manager.SecondHalf ? MatchTurnManager.MatchDuration : MatchTurnManager.HalfDuration;
            float warn = MatchTurnManager.HalfDuration * 5f / 45f;
            urgent = halfEnd - manager.Elapsed <= warn;
        }
        timeText.color = urgent && Mathf.Repeat(Time.unscaledTime, 1f) < 0.5f ? new Color(1f, 0.4f, 0.35f) : Color.white;
        if (manager != null)
        {
            homeScore.text = manager.ScorePlayer.ToString();
            awayScore.text = manager.ScoreOpponent.ToString();
        }
    }

    // Gümüş çerçeveli panel: aynı şekil arkada gümüş, önde birkaç piksel içeride renkli
    RectTransform Framed(string name, Vector2 aMin, Vector2 aMax, Color color, Sprite sprite)
    {
        var frame = Rect(transform, name, aMin, aMax, Silver, sprite);
        var fill = Rect(frame, "Fill", Vector2.zero, Vector2.one, color, sprite);
        fill.offsetMin = new Vector2(4f, 4f);
        fill.offsetMax = new Vector2(-4f, -4f);
        return fill;
    }

    void Bar(Transform parent, string name, Vector2 aMin, Vector2 aMax, Color color) => Rect(parent, name, aMin, aMax, color, null);

    static RectTransform Rect(Transform parent, string name, Vector2 aMin, Vector2 aMax, Color color, Sprite sprite)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
        return rt;
    }

    Text MakeText(Transform parent, string name, string text, int size, Vector2 aMin, Vector2 aMax)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var t = go.GetComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.raycastTarget = false;
        t.resizeTextForBestFit = true;
        t.resizeTextMinSize = 14;
        t.resizeTextMaxSize = size;
        var o = go.AddComponent<Outline>();
        o.effectColor = new Color(0f, 0f, 0f, 0.6f);
        o.effectDistance = new Vector2(2f, -2f);
        return t;
    }
}

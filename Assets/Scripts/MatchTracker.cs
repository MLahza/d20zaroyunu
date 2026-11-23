using UnityEngine;
using UnityEngine.UI;

// Maç takip sistemi: mini saha, oyuncular, top ve skor.
// Ana sahnedeki "MatchTracker" paneline eklidir (zar panelinin üstü).
public class MatchTracker : MonoBehaviour
{
    // Yerleşim (bu panelin içinde): üstte skor, altta saha
    static readonly Vector2 PitchMin = new Vector2(0f, 0f), PitchMax = new Vector2(1f, 0.815f);
    static readonly Vector2 ScoreMin = new Vector2(0f, 0.825f), ScoreMax = new Vector2(1f, 1f);

    // Sahadaki konumlar (0-1, sahaya göre). İlki kaleci. Sol takım = sen, sağ takım = rakip.
    static readonly Vector2[] HomeBase =
    {
        new Vector2(0.136f, 0.553f), new Vector2(0.202f, 0.877f), new Vector2(0.396f, 0.819f),
        new Vector2(0.338f, 0.538f), new Vector2(0.348f, 0.214f),
    };
    static readonly Vector2[] AwayBase =
    {
        new Vector2(0.882f, 0.583f), new Vector2(0.579f, 0.793f), new Vector2(0.740f, 0.834f),
        new Vector2(0.755f, 0.503f), new Vector2(0.606f, 0.220f),
    };
    static readonly float[] BallX = { 0.30f, 0.58f, 0.80f };   // hücum eden takıma göre faz başına top konumu

    static readonly Color HomeColor = new Color(0.25f, 0.55f, 1f);
    static readonly Color AwayColor = new Color(1f, 0.35f, 0.3f);

    MatchTurnManager manager;
    Font font;
    RectTransform pitch;
    readonly RectTransform[] home = new RectTransform[5];
    readonly RectTransform[] away = new RectTransform[5];
    readonly Outline[] homeRing = new Outline[5];
    readonly Outline[] awayRing = new Outline[5];
    RectTransform ball;
    Text scoreText, infoText, goalText;

    int scoreHome, scoreAway;
    float goalTimer;
    Possession goalBy;
    Vector2 ballPos = new Vector2(0.5f, 0.5f);

    void Awake() => Build();

    // Arayüzü (yeniden) kurar. Editörde sahne düzenlenirken de çağrılır, Play'de Awake çağırır.
    public void Build()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
        }
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        BuildUI();
    }

    void OnDestroy()
    {
        if (manager != null) manager.OnGoalScored -= OnGoal;
    }

    void BuildUI()
    {
        var scoreBar = MakeRect(transform, "ScoreBar", ScoreMin, ScoreMax, new Color(0.08f, 0.08f, 0.12f, 0.95f));
        scoreText = MakeText(scoreBar, "Score", 26, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        scoreText.supportRichText = true;
        scoreText.fontStyle = FontStyle.Bold;

        pitch = MakeRect(transform, "Pitch", PitchMin, PitchMax, new Color(0.1f, 0.45f, 0.18f, 1f));

        // Saha çizgileri
        const float t = 2f;
        Box(0f, 1f, 0f, 1f, t);                  // dış çizgi
        VLine(0.5f, 0f, 1f, t);                  // orta çizgi
        Box(0f, 0.158f, 0.40f, 0.715f, t);       // sol ceza sahası
        Box(0.842f, 1f, 0.40f, 0.715f, t);       // sağ ceza sahası
        var circle = MakeRect(pitch, "CenterCircle", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white);
        circle.sizeDelta = new Vector2(58f, 58f);
        var ci = circle.GetComponent<Image>();
        ci.sprite = CircleSprite(64, true, 2.5f);
        ci.raycastTarget = false;

        for (int i = 0; i < 5; i++)
        {
            home[i] = MakePlayer($"Home_{i}", HomeColor, out homeRing[i]);
            away[i] = MakePlayer($"Away_{i}", AwayColor, out awayRing[i]);
            SetPos(home[i], HomeBase[i]);
            SetPos(away[i], AwayBase[i]);
        }

        ball = MakeRect(pitch, "Ball", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white);
        ball.sizeDelta = new Vector2(11f, 11f);
        var bi = ball.GetComponent<Image>();
        bi.sprite = CircleSprite(24, false, 0f);
        bi.raycastTarget = false;
        var bo = ball.gameObject.AddComponent<Outline>();
        bo.effectColor = Color.black;
        bo.effectDistance = new Vector2(1f, -1f);
        SetPos(ball, ballPos);

        infoText = MakeText(pitch, "Info", 15, new Vector2(0.01f, 0.88f), new Vector2(0.6f, 1f), TextAnchor.MiddleLeft);
        infoText.fontStyle = FontStyle.Bold;

        goalText = MakeText(pitch, "Goal", 40, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        goalText.text = "GOOOL!";
        goalText.fontStyle = FontStyle.Bold;
        goalText.color = new Color(1f, 0.9f, 0.2f);
        goalText.gameObject.AddComponent<Outline>().effectColor = Color.black;
        goalText.gameObject.SetActive(false);

        RefreshScore();
    }

    void Update()
    {
        if (manager == null)
        {
            manager = FindFirstObjectByType<MatchTurnManager>();
            if (manager == null) return;
            manager.OnGoalScored += OnGoal;
        }


        bool goalShown = goalTimer > 0f;
        if (goalShown) goalTimer -= Time.unscaledDeltaTime;

        Possession att = goalShown ? goalBy : manager.CurrentPossession;
        int phase = goalShown ? 2 : (int)manager.CurrentPhase;
        bool homeAttacks = att == Possession.Player;

        // Top: hücum eden takımın hedefine doğru ilerler, gol anında kalede.
        float bx = goalShown ? 0.975f : BallX[phase];
        float by = goalShown ? 0.5f : (phase == 1 ? 0.62f : 0.5f);
        Vector2 ballTarget = new Vector2(homeAttacks ? bx : 1f - bx, by);

        float k = 1f - Mathf.Exp(-7f * Time.unscaledDeltaTime);
        ballPos = Vector2.Lerp(ballPos, ballTarget, k);
        SetPos(ball, ballPos);

        // Oyuncular: hücum eden takım öne çıkar, savunan geri çekilir. Kaleciler sabit.
        for (int i = 0; i < 5; i++)
        {
            MovePlayer(home[i], HomeBase[i], i == 0, +1f, homeAttacks, phase, k);
            MovePlayer(away[i], AwayBase[i], i == 0, -1f, !homeAttacks, phase, k);
            homeRing[i].enabled = homeAttacks;
            awayRing[i].enabled = !homeAttacks;
        }

        if (goalShown)
        {
            goalText.gameObject.SetActive(true);
            goalText.color = Mathf.Repeat(Time.unscaledTime * 4f, 1f) < 0.5f ? new Color(1f, 0.9f, 0.2f) : Color.white;
        }
        else goalText.gameObject.SetActive(false);

        infoText.text = $"FAZ {phase + 1}/3";
    }

    void OnGoal()
    {
        goalBy = manager.CurrentPossession;   // olay, sıra değişmeden önce tetiklenir
        if (goalBy == Possession.Player) scoreHome++; else scoreAway++;
        goalTimer = 1.6f;
        RefreshScore();
    }

    void RefreshScore()
    {
        scoreText.text = "<color=#5aa0ff>SEN</color>  " + scoreHome + " - " + scoreAway + "  <color=#ff6a5a>RAKİP</color>";
    }

    void MovePlayer(RectTransform rt, Vector2 basePos, bool keeper, float teamDir, bool attacking, int phase, float k)
    {
        Vector2 target = basePos;
        if (!keeper)
        {
            float shift = (attacking ? 0.05f : -0.03f) * phase * teamDir;
            target.x = Mathf.Clamp(basePos.x + shift, 0.05f, 0.95f);
        }
        SetPos(rt, Vector2.Lerp(rt.anchorMin, target, keeper ? 1f : k));
    }

    static void SetPos(RectTransform rt, Vector2 p)
    {
        rt.anchorMin = rt.anchorMax = p;
        rt.anchoredPosition = Vector2.zero;
    }

    RectTransform MakePlayer(string name, Color color, out Outline ring)
    {
        var rt = MakeRect(pitch, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), color);
        rt.sizeDelta = new Vector2(17f, 17f);
        var img = rt.GetComponent<Image>();
        img.sprite = CircleSprite(32, false, 0f);
        img.raycastTarget = false;
        ring = rt.gameObject.AddComponent<Outline>();
        ring.effectColor = Color.white;
        ring.effectDistance = new Vector2(1.5f, -1.5f);
        ring.enabled = false;
        return rt;
    }

    // ---- saha çizgisi yardımcıları ----
    void Box(float x0, float x1, float y0, float y1, float t)
    {
        HLine(y0, x0, x1, t); HLine(y1, x0, x1, t);
        VLine(x0, y0, y1, t); VLine(x1, y0, y1, t);
    }

    void HLine(float y, float x0, float x1, float t)
    {
        var r = MakeRect(pitch, "Line", new Vector2(x0, y), new Vector2(x1, y), new Color(1f, 1f, 1f, 0.9f));
        r.offsetMin = new Vector2(0f, -t * 0.5f);
        r.offsetMax = new Vector2(0f, t * 0.5f);
        r.GetComponent<Image>().raycastTarget = false;
    }

    void VLine(float x, float y0, float y1, float t)
    {
        var r = MakeRect(pitch, "Line", new Vector2(x, y0), new Vector2(x, y1), new Color(1f, 1f, 1f, 0.9f));
        r.offsetMin = new Vector2(-t * 0.5f, 0f);
        r.offsetMax = new Vector2(t * 0.5f, 0f);
        r.GetComponent<Image>().raycastTarget = false;
    }

    // ---- UI yardımcıları ----
    static RectTransform MakeRect(Transform parent, string name, Vector2 aMin, Vector2 aMax, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return rt;
    }

    Text MakeText(Transform parent, string name, int size, Vector2 aMin, Vector2 aMax, TextAnchor anchor)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var t = go.GetComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.alignment = anchor;
        t.color = Color.white;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    static Sprite CircleSprite(int size, bool ringOnly, float thickness)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        float r = size * 0.5f, c = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
            float a = Mathf.Clamp01(r - d);
            if (ringOnly) a *= Mathf.Clamp01(d - (r - thickness));
            tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }
}

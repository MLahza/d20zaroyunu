using UnityEngine;
using UnityEngine.UI;

// Maç takip sistemi: mini saha, oyuncular, top ve skor.
// Ana sahnedeki "MatchTracker" paneline eklidir (zar panelinin üstü).
public class MatchTracker : MonoBehaviour
{
    // Yerleşim (bu panelin içinde): üstte skor, altta saha
    static readonly Vector2 PitchMin = new Vector2(0f, 0f), PitchMax = new Vector2(1f, 0.815f);
    static readonly Vector2 ScoreMin = new Vector2(0f, 0.825f), ScoreMax = new Vector2(1f, 1f);

    const int TeamSize = Formation.Size;   // takım başına oyuncu; ilki kaleci. Sol takım = sen, sağ takım = rakip.
    static readonly float[] ZoneX = { 0.10f, 0.30f, 0.50f, 0.70f, 0.90f };   // hücum eden takıma göre 5 eşit bloğun ortası (bölge adları sahada yazılmaz)
    static readonly float[] LaneY = { 0.82f, 0.5f, 0.18f };            // sol kanat / merkez / sağ kanat (hücum yönüne göre)

    static readonly Color HomeColor = new Color(0.25f, 0.55f, 1f);
    static readonly Color AwayColor = new Color(1f, 0.35f, 0.3f);

    MatchTurnManager manager;
    Font font;
    RectTransform pitch;
    readonly RectTransform[] home = new RectTransform[TeamSize];
    readonly RectTransform[] away = new RectTransform[TeamSize];
    readonly Outline[] homeRing = new Outline[TeamSize];
    readonly Outline[] awayRing = new Outline[TeamSize];
    RectTransform ball;
    RectTransform zoneBlock;           // topun olduğu saha bloğu, hafif parlak
    RawImage markings;                 // saha çizgileri: saha boyutuna göre koddan çizilen doku
    readonly Text[] homeNum = new Text[TeamSize];
    readonly Text[] awayNum = new Text[TeamSize];
    float sizedForHeight = -1f, sizedForWidth = -1f;
    Text scoreText, infoText, goalText;

    int scoreHome, scoreAway;
    float goalTimer;
    Possession goalBy;
    Vector2 ballPos = new Vector2(0.5f, 0.5f);

    // Verilirse skor tablosu bu alanda kurulur (ör. ekranın sağ üst köşesi) ve saha tüm paneli kaplar.
    public RectTransform scoreAnchor;
    public bool showScore = true;   // false: skoru üstteki ScoreBoardUI gösterir, saha tüm paneli kaplar

    void Awake() => Build();

    // Arayüzü (yeniden) kurar. Editörde sahne düzenlenirken de çağrılır, Play'de Awake çağırır.
    public void Build()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
        }
        if (scoreAnchor != null)
            for (int i = scoreAnchor.childCount - 1; i >= 0; i--)
            {
                var child = scoreAnchor.GetChild(i).gameObject;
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
        bool external = scoreAnchor != null || !showScore;
        scoreText = null;
        if (showScore)
        {
            var scoreBar = scoreAnchor != null
                ? MakeRect(scoreAnchor, "ScoreBar", Vector2.zero, Vector2.one, new Color(0.08f, 0.08f, 0.12f, 0.95f))
                : MakeRect(transform, "ScoreBar", ScoreMin, ScoreMax, new Color(0.08f, 0.08f, 0.12f, 0.95f));
            scoreText = MakeText(scoreBar, "Score", scoreAnchor != null ? 34 : 26, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
            scoreText.supportRichText = true;
            scoreText.fontStyle = FontStyle.Bold;
        }

        // Çim: açık yeşil dikey şeritler
        pitch = MakeRect(transform, "Pitch", PitchMin, external ? Vector2.one : PitchMax, Color.white);
        var pitchImg = pitch.GetComponent<Image>();
        pitchImg.sprite = StripeSprite();
        pitchImg.type = Image.Type.Simple;

        // 5 eşit blok: aralarında soluk çizgi, topun olduğu blok hafif parlak
        zoneBlock = MakeRect(pitch, "ZoneBlock", Vector2.zero, Vector2.one, new Color(1f, 1f, 0.6f, 0.13f));
        for (int i = 1; i < ZoneX.Length; i++)
        {
            float x = i / (float)ZoneX.Length;
            MakeRect(pitch, $"ZoneLine_{i}", new Vector2(x - 0.001f, 0f), new Vector2(x + 0.001f, 1f), new Color(1f, 1f, 1f, 0.25f));
        }

        // Kaleler (çizginin dışında, filelerle)
        BuildGoal("Goal_Left", true);
        BuildGoal("Goal_Right", false);

        // Saha çizgileri: gerçek oranlarla (ceza sahası, kale alanı, penaltı noktası ve yayı, orta yuvarlak, köşe yayları)
        var mgo = new GameObject("Markings", typeof(RectTransform), typeof(RawImage));
        mgo.transform.SetParent(pitch, false);
        var mrt = (RectTransform)mgo.transform;
        mrt.anchorMin = Vector2.zero;
        mrt.anchorMax = Vector2.one;
        mrt.offsetMin = mrt.offsetMax = Vector2.zero;
        markings = mgo.GetComponent<RawImage>();
        markings.raycastTarget = false;
        markings.color = new Color(1f, 1f, 1f, 0.92f);

        for (int i = 0; i < TeamSize; i++)
        {
            home[i] = MakePlayer($"Home_{i}", HomeColor, i + 1, out homeRing[i], out homeNum[i]);
            away[i] = MakePlayer($"Away_{i}", AwayColor, i + 1, out awayRing[i], out awayNum[i]);
            SetPos(home[i], Formation.Home(i));
            SetPos(away[i], Formation.Away(i));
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

        infoText = MakeText(pitch, "Info", 13, new Vector2(0.01f, 0.88f), new Vector2(0.99f, 1f), TextAnchor.MiddleLeft);
        infoText.fontStyle = FontStyle.Bold;
        var infoShadow = infoText.gameObject.AddComponent<Outline>();
        infoShadow.effectColor = new Color(0f, 0.15f, 0f, 0.85f);
        infoShadow.effectDistance = new Vector2(2f, -2f);

        goalText = MakeText(pitch, "Goal", 40, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        goalText.text = "GOOOL!";
        goalText.fontStyle = FontStyle.Bold;
        goalText.color = new Color(1f, 0.9f, 0.2f);
        goalText.gameObject.AddComponent<Outline>().effectColor = Color.black;
        goalText.gameObject.SetActive(false);

        RefreshScore();
    }

    // Seçilen takımların rengi ve dizilişi (mevki sırasıyla) sahadaki noktalara uygulanır
    public void SetTeams(MatchTeam homeTeam, MatchTeam awayTeam)
    {
        for (int i = 0; i < TeamSize; i++)
        {
            home[i].Find("Fill").GetComponent<Image>().color = homeTeam.Data.color;
            away[i].Find("Fill").GetComponent<Image>().color = awayTeam.Data.color;
            homeNum[i].text = homeTeam.Lineup[i].number.ToString();
            awayNum[i].text = awayTeam.Lineup[i].number.ToString();
        }
    }

    // Saha büyüklüğüne göre oyuncu, top, orta yuvarlak ve yazı boyutları
    void ApplySizes()
    {
        if (pitch == null) return;
        float h = pitch.rect.height, w = pitch.rect.width;
        if (h <= 1f || (Mathf.Abs(h - sizedForHeight) < 1f && Mathf.Abs(w - sizedForWidth) < 1f)) return;
        sizedForHeight = h;
        sizedForWidth = w;

        if (markings != null) markings.texture = MarkingsTexture(Mathf.RoundToInt(w), Mathf.RoundToInt(h));

        float dot = Mathf.Clamp(h * 0.07f, 16f, 42f);
        float ringW = Mathf.Max(2f, dot * 0.1f);
        int numSize = Mathf.RoundToInt(dot * 0.5f);
        for (int i = 0; i < TeamSize; i++)
        {
            if (home[i] != null) home[i].sizeDelta = new Vector2(dot, dot);
            if (away[i] != null) away[i].sizeDelta = new Vector2(dot, dot);
            if (homeRing[i] != null) homeRing[i].effectDistance = new Vector2(ringW, -ringW);
            if (awayRing[i] != null) awayRing[i].effectDistance = new Vector2(ringW, -ringW);
            if (homeNum[i] != null) homeNum[i].fontSize = numSize;
            if (awayNum[i] != null) awayNum[i].fontSize = numSize;
        }
        if (ball != null) ball.sizeDelta = Vector2.one * dot * 0.5f;

        float s = h / 200f;
        if (scoreText != null && scoreAnchor == null) scoreText.fontSize = Mathf.RoundToInt(Mathf.Clamp(26f * s * 0.6f, 24f, 46f));
        if (infoText != null) infoText.fontSize = Mathf.RoundToInt(Mathf.Clamp(13f * s * 0.7f, 13f, 26f));
        if (goalText != null) goalText.fontSize = Mathf.RoundToInt(Mathf.Clamp(40f * s * 0.7f, 40f, 96f));
    }

    void Update()
    {
        ApplySizes();
        if (manager == null)
        {
            manager = FindAnyObjectByType<MatchTurnManager>();
            if (manager == null) return;
            manager.OnGoalScored += OnGoal;
        }


        bool goalShown = goalTimer > 0f;
        if (goalShown) goalTimer -= Time.unscaledDeltaTime;

        Possession att = goalShown ? goalBy : manager.CurrentPossession;
        var state = manager.State;
        int phase = goalShown ? 4 : (int)state.zone;   // 0-4: kale → forvet sahası
        bool homeAttacks = att == Possession.Player;

        int block = homeAttacks ? phase : ZoneX.Length - 1 - phase;
        zoneBlock.anchorMin = new Vector2(block / (float)ZoneX.Length, 0f);
        zoneBlock.anchorMax = new Vector2((block + 1) / (float)ZoneX.Length, 1f);

        // Top: gerçek konumu (bölge + kulvar), gol anında kalede.
        float bx = goalShown ? 0.975f : ZoneX[phase];
        float by = goalShown ? 0.5f : LaneY[(int)state.lane];
        if (!goalShown && state.setPiece == SetPiece.Corner) { bx = 0.985f; by = state.lane == Lane.Left ? 0.97f : 0.03f; }
        else if (!goalShown && state.setPiece == SetPiece.Penalty) { bx = 0.89f; by = 0.5f; }
        else if (!goalShown && state.setPiece == SetPiece.ThrowIn) by = state.lane == Lane.Left ? 0.98f : 0.02f;
        if (!homeAttacks) by = 1f - by;   // rakip ters yöne hücum eder: kanatlar da ters
        Vector2 ballTarget = new Vector2(homeAttacks ? bx : 1f - bx, by);

        float k = 1f - Mathf.Exp(-7f * Time.unscaledDeltaTime);
        ballPos = Vector2.Lerp(ballPos, ballTarget, k);
        SetPos(ball, ballPos);

        // Oyuncular topun gittiği yere göre konumlanır: hücum eden takım blok halinde ileri çıkar,
        // topa en yakın oyuncu topu taşır; savunan takım kalesine çekilir, en yakın savunmacı baskı yapar.
        var homeT = new Vector2[TeamSize];
        var awayT = new Vector2[TeamSize];
        for (int i = 0; i < TeamSize; i++)
        {
            homeT[i] = TeamTarget(Formation.Home(i), i == 0, +1f, homeAttacks, ballTarget);
            awayT[i] = TeamTarget(Formation.Away(i), i == 0, -1f, !homeAttacks, ballTarget);
        }
        var attT = homeAttacks ? homeT : awayT;
        var defT = homeAttacks ? awayT : homeT;
        float attDir = homeAttacks ? 1f : -1f;
        attT[NearestOutfield(attT, ballTarget)] = ClampPitch(ballTarget - new Vector2(attDir * 0.03f, 0f));   // topu taşıyan
        defT[NearestOutfield(defT, ballTarget)] = ClampPitch(ballTarget + new Vector2(attDir * 0.045f, 0f));  // top ile kale arasında baskı

        float kp = 1f - Mathf.Exp(-4.5f * Time.unscaledDeltaTime);   // oyuncular toptan biraz yavaş, akıcı takip
        for (int i = 0; i < TeamSize; i++)
        {
            SetPos(home[i], Vector2.Lerp(home[i].anchorMin, homeT[i], kp));
            SetPos(away[i], Vector2.Lerp(away[i].anchorMin, awayT[i], kp));
            homeRing[i].enabled = homeAttacks;
            awayRing[i].enabled = !homeAttacks;
        }

        if (goalShown)
        {
            goalText.gameObject.SetActive(true);
            goalText.color = Mathf.Repeat(Time.unscaledTime * 4f, 1f) < 0.5f ? new Color(1f, 0.9f, 0.2f) : Color.white;
        }
        else goalText.gameObject.SetActive(false);

        infoText.text = goalShown ? "" : ZoneLabel(state);
    }

    static string ZoneLabel(PlayState s)
    {
        string l = s.lane == Lane.Left ? "SOL" : s.lane == Lane.Right ? "SAĞ" : "MERKEZ";
        if (s.setPiece != SetPiece.None) return $"{PlayState.SetPieceName(s.setPiece).ToUpper(new System.Globalization.CultureInfo("tr-TR"))}";
        string b = s.ball == BallHeight.Air ? " · HAVADA" : "";
        string p = "";
        if (s.passStreak > 0)
        {
            string col = s.passStreak >= HandDealer.PressureMax ? "#FF6A5A" : s.passStreak >= HandDealer.PressureHigh ? "#FFB347" : "#FFE27A";
            p = $"   <color={col}>BASKI {s.passStreak}</color>";
        }
        return $"{l}{b}{p}";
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
        if (scoreText == null) return;
        scoreText.text = "<color=#5aa0ff>SEN</color>  " + scoreHome + " - " + scoreAway + "  <color=#ff6a5a>RAKİP</color>";
    }

    // Takım dizilişinin topa göre kayması. dir: +1 sağa hücum eden (sen), -1 sola hücum eden (rakip).
    static Vector2 TeamTarget(Vector2 basePos, bool keeper, float dir, bool attacking, Vector2 ball)
    {
        if (keeper) return new Vector2(basePos.x, 0.5f + (ball.y - 0.5f) * 0.25f);   // kaleci çizgide, topa göre kayar

        float baseF = dir > 0f ? basePos.x : 1f - basePos.x;   // takımın kendi hücum yönünde ilerleme (0 = kendi kalesi)
        float ballF = dir > 0f ? ball.x : 1f - ball.x;
        float f, y;
        if (attacking)
        {
            f = baseF + (ballF - 0.42f) * 0.75f;          // blok topla birlikte ileri çıkar
            y = Mathf.Lerp(basePos.y, ball.y, 0.35f);     // topun olduğu kanada kayar
        }
        else
        {
            f = baseF + (ballF - 0.62f) * 0.55f;          // top kalesine yaklaştıkça geri çekilir
            y = Mathf.Lerp(basePos.y, ball.y, 0.45f);     // topun tarafına sıkışır
        }
        f = Mathf.Clamp(f, 0.06f, 0.96f);
        return ClampPitch(new Vector2(dir > 0f ? f : 1f - f, y));
    }

    static int NearestOutfield(Vector2[] targets, Vector2 ball)
    {
        int best = 1;
        float bestD = float.MaxValue;
        for (int i = 1; i < targets.Length; i++)   // 0 = kaleci
        {
            float d = (targets[i] - ball).sqrMagnitude;
            if (d < bestD) { bestD = d; best = i; }
        }
        return best;
    }

    static Vector2 ClampPitch(Vector2 p) => new Vector2(Mathf.Clamp(p.x, 0.03f, 0.97f), Mathf.Clamp(p.y, 0.05f, 0.95f));

    static void SetPos(RectTransform rt, Vector2 p)
    {
        rt.anchorMin = rt.anchorMax = p;
        rt.anchoredPosition = Vector2.zero;
    }

    // Oyuncu rozeti: beyaz çerçeve, takım renginde iç daire ve forma numarası
    RectTransform MakePlayer(string name, Color color, int number, out Outline ring, out Text num)
    {
        var rt = MakeRect(pitch, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white);
        rt.sizeDelta = new Vector2(22f, 22f);
        var img = rt.GetComponent<Image>();
        img.sprite = CircleSprite(64, false, 0f);
        var shadow = rt.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
        shadow.effectDistance = new Vector2(2f, -3f);

        var fill = MakeRect(rt, "Fill", new Vector2(0.14f, 0.14f), new Vector2(0.86f, 0.86f), color);
        fill.GetComponent<Image>().sprite = CircleSprite(64, false, 0f);

        num = MakeText(rt, "Num", 11, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        num.text = number.ToString();
        num.fontStyle = FontStyle.Bold;

        // hücum eden takımı belirten sarı hale
        ring = rt.gameObject.AddComponent<Outline>();
        ring.effectColor = new Color(1f, 0.85f, 0.2f, 1f);
        ring.effectDistance = new Vector2(2f, -2f);
        ring.enabled = false;
        return rt;
    }

    // Kale: çizginin dışında, fileli (left = sol kale)
    void BuildGoal(string name, bool left)
    {
        float depth = 0.03f;
        var g = MakeRect(pitch, name, new Vector2(left ? -depth : 1f, 0.42f), new Vector2(left ? 0f : 1f + depth, 0.58f), new Color(1f, 1f, 1f, 0f));
        var netGo = new GameObject("Net", typeof(RectTransform), typeof(RawImage));
        netGo.transform.SetParent(g, false);
        var nrt = (RectTransform)netGo.transform;
        nrt.anchorMin = Vector2.zero;
        nrt.anchorMax = Vector2.one;
        nrt.offsetMin = nrt.offsetMax = Vector2.zero;
        var net = netGo.GetComponent<RawImage>();
        net.texture = NetTexture();
        net.uvRect = new Rect(0f, 0f, 2f, 5f);
        net.raycastTarget = false;
        net.color = new Color(1f, 1f, 1f, 0.75f);

        var frame = new Color(1f, 1f, 1f, 1f);
        Bar(g, new Vector2(0f, 0.96f), new Vector2(1f, 1f), frame);           // üst
        Bar(g, new Vector2(0f, 0f), new Vector2(1f, 0.04f), frame);           // alt
        Bar(g, left ? new Vector2(0f, 0f) : new Vector2(0.88f, 0f), left ? new Vector2(0.12f, 1f) : new Vector2(1f, 1f), frame);   // arka
    }

    static void Bar(RectTransform parent, Vector2 aMin, Vector2 aMax, Color c)
    {
        var r = MakeRect(parent, "Frame", aMin, aMax, c);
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

    // ---- Koddan üretilen dokular ----
    static Sprite stripeSprite;
    static Sprite StripeSprite()
    {
        if (stripeSprite != null) return stripeSprite;
        const int stripes = 14, w = stripes * 8, h = 4;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "PitchStripes" };
        var c1 = new Color(0.42f, 0.72f, 0.2f, 1f);
        var c2 = new Color(0.48f, 0.79f, 0.25f, 1f);
        for (int x = 0; x < w; x++)
        for (int y = 0; y < h; y++)
            tex.SetPixel(x, y, (x / 8) % 2 == 0 ? c1 : c2);
        tex.Apply(false, true);
        stripeSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        return stripeSprite;
    }

    static Texture2D netTex;
    static Texture2D NetTexture()
    {
        if (netTex != null) return netTex;
        const int n = 16;
        netTex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Repeat, name = "GoalNet" };
        for (int x = 0; x < n; x++)
        for (int y = 0; y < n; y++)
        {
            bool line = x == 0 || y == 0;
            netTex.SetPixel(x, y, line ? new Color(1f, 1f, 1f, 0.9f) : new Color(0.85f, 0.9f, 0.85f, 0.18f));
        }
        netTex.Apply(false, true);
        return netTex;
    }

    Texture2D markingsTex;

    // Saha çizgileri gerçek ölçülerle (105 x 68 m) sahanın piksel boyutuna göre çizilir.
    Texture2D MarkingsTexture(int w, int h)
    {
        w = Mathf.Clamp(w, 64, 2048);
        h = Mathf.Clamp(h, 64, 2048);
        if (markingsTex != null) { if (Application.isPlaying) Destroy(markingsTex); else DestroyImmediate(markingsTex); }
        var px = new Color[w * h];
        float lw = Mathf.Max(2f, h * 0.006f);
        float m = lw;                                   // dış çizgi tam görünsün
        float sx = (w - 2f * m) / 105f, sy = (h - 2f * m) / 68f;
        float cy = h * 0.5f;

        void Seg(float x0, float y0, float x1, float y1)
        {
            var a = new Vector2(x0, y0); var b = new Vector2(x1, y1); var ab = b - a;
            float len2 = Mathf.Max(ab.sqrMagnitude, 0.001f);
            int xa = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(x0, x1) - lw)), xb = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(x0, x1) + lw));
            int ya = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(y0, y1) - lw)), yb = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(y0, y1) + lw));
            for (int y = ya; y <= yb; y++)
            for (int x = xa; x <= xb; x++)
            {
                var p = new Vector2(x, y);
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2);
                float d = Vector2.Distance(p, a + ab * t);
                float al = Mathf.Clamp01(lw * 0.5f - d + 0.5f);
                if (al > px[y * w + x].a) px[y * w + x] = new Color(1f, 1f, 1f, al);
            }
        }
        void RectLine(float x0, float y0, float x1, float y1) { Seg(x0, y0, x1, y0); Seg(x1, y0, x1, y1); Seg(x1, y1, x0, y1); Seg(x0, y1, x0, y0); }
        void Ring(float ccx, float ccy, float r, System.Func<float, bool> keepX)
        {
            int xa = Mathf.Max(0, Mathf.FloorToInt(ccx - r - lw)), xb = Mathf.Min(w - 1, Mathf.CeilToInt(ccx + r + lw));
            int ya = Mathf.Max(0, Mathf.FloorToInt(ccy - r - lw)), yb = Mathf.Min(h - 1, Mathf.CeilToInt(ccy + r + lw));
            for (int y = ya; y <= yb; y++)
            for (int x = xa; x <= xb; x++)
            {
                if (keepX != null && !keepX(x)) continue;
                float d = Mathf.Abs(Mathf.Sqrt((x - ccx) * (x - ccx) + (y - ccy) * (y - ccy)) - r);
                float al = Mathf.Clamp01(lw * 0.5f - d + 0.5f);
                if (al > px[y * w + x].a) px[y * w + x] = new Color(1f, 1f, 1f, al);
            }
        }
        void Spot(float ccx, float ccy, float r)
        {
            for (int y = Mathf.Max(0, Mathf.FloorToInt(ccy - r - 1)); y <= Mathf.Min(h - 1, Mathf.CeilToInt(ccy + r + 1)); y++)
            for (int x = Mathf.Max(0, Mathf.FloorToInt(ccx - r - 1)); x <= Mathf.Min(w - 1, Mathf.CeilToInt(ccx + r + 1)); x++)
            {
                float d = Mathf.Sqrt((x - ccx) * (x - ccx) + (y - ccy) * (y - ccy));
                float al = Mathf.Clamp01(r - d + 0.5f);
                if (al > px[y * w + x].a) px[y * w + x] = new Color(1f, 1f, 1f, al);
            }
        }

        float L = m, R = w - m, B = m, T = h - m;
        RectLine(L, B, R, T);                                   // dış çizgi
        Seg(w * 0.5f, B, w * 0.5f, T);                          // orta çizgi
        Ring(w * 0.5f, cy, 9.15f * sy, null);                   // orta yuvarlak
        Spot(w * 0.5f, cy, lw * 1.3f);

        float boxD = 16.5f * sx, boxH = 20.16f * sy, areaD = 5.5f * sx, areaH = 9.16f * sy, spotD = 11f * sx;
        float arcR = 9.15f * sx * 0.75f, cornerR = 1.4f * sx;
        // sol taraf
        RectLine(L, cy - boxH, L + boxD, cy + boxH);
        RectLine(L, cy - areaH, L + areaD, cy + areaH);
        Spot(L + spotD, cy, lw * 1.2f);
        Ring(L + spotD, cy, arcR, x => x > L + boxD + lw * 0.5f);
        // sağ taraf
        RectLine(R - boxD, cy - boxH, R, cy + boxH);
        RectLine(R - areaD, cy - areaH, R, cy + areaH);
        Spot(R - spotD, cy, lw * 1.2f);
        Ring(R - spotD, cy, arcR, x => x < R - boxD - lw * 0.5f);
        // köşe yayları
        Ring(L, B, cornerR, x => x >= L); Ring(L, T, cornerR, x => x >= L);
        Ring(R, B, cornerR, x => x <= R); Ring(R, T, cornerR, x => x <= R);

        markingsTex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "PitchMarkings" };
        markingsTex.SetPixels(px);
        markingsTex.Apply(false, true);
        return markingsTex;
    }
}

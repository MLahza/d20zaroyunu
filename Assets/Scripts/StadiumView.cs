using UnityEngine;
using UnityEngine.UI;

// Stadyum arka planı: ekran boyu tribün (koddan çizilen seyirciler), sahanın etrafında çim kenar
// ve reklam panoları. Görseller koddan üretilir; Play'de Awake yeniden kurar.
public class StadiumView : MonoBehaviour
{
    // Sahanın (MatchTracker paneli) ekran üzerindeki konumu, 0-1
    public Vector2 pitchMin = new Vector2(0.16f, 0.215f);
    public Vector2 pitchMax = new Vector2(0.84f, 0.84f);

    static readonly string[] BoardTexts = { "D20 FOOTBALL", "ZARINI AT • GOLÜNÜ AT", "KART • ZAR • GOL", "D20 FOOTBALL", "TAKTİK SENDE" };

    Font font;

    void Awake() => Build();

    public void Build()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
        }
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Tribün: ekranın tamamı, döşenmiş seyirci dokusu
        var stands = new GameObject("Stands", typeof(RectTransform), typeof(RawImage));
        stands.transform.SetParent(transform, false);
        Stretch((RectTransform)stands.transform, Vector2.zero, Vector2.one);
        var raw = stands.GetComponent<RawImage>();
        raw.texture = CrowdTexture();
        raw.uvRect = new Rect(0f, 0f, 2.6f, 5.2f);   // 1024x256 doku: ekranda ~46 px'lik seyirciler
        raw.color = new Color(0.6f, 0.62f, 0.68f, 1f);    // kısık: saha öne çıksın, arayüz okunaklı kalsın
        raw.raycastTarget = false;

        // Çim kenar (saha çizgilerinin dışındaki çim)
        const float mx = 0.025f, my = 0.03f;
        Vector2 aMin = pitchMin - new Vector2(mx, my), aMax = pitchMax + new Vector2(mx, my);
        Panel("Apron", aMin, aMax, new Color(0.36f, 0.64f, 0.17f, 1f));

        // Reklam panoları: çim kenarın çevresinde
        const float bh = 0.034f, bw = 0.016f;
        Board("Board_Top", new Vector2(aMin.x - bw, aMax.y), new Vector2(aMax.x + bw, aMax.y + bh), false, 0);
        Board("Board_Bottom", new Vector2(aMin.x - bw, aMin.y - bh), new Vector2(aMax.x + bw, aMin.y), false, 2);
        Board("Board_Left", new Vector2(aMin.x - bw, aMin.y), new Vector2(aMin.x, aMax.y), true, 1);
        Board("Board_Right", new Vector2(aMax.x, aMin.y), new Vector2(aMax.x + bw, aMax.y), true, 3);
    }

    void Board(string name, Vector2 aMin, Vector2 aMax, bool vertical, int offset)
    {
        var board = Panel(name, aMin, aMax, new Color(0.08f, 0.32f, 0.85f, 1f));
        var edge = board.gameObject.AddComponent<Outline>();
        edge.effectColor = new Color(0.02f, 0.08f, 0.25f, 0.9f);
        edge.effectDistance = new Vector2(2f, -2f);

        // Panoyu eşit parçalara bölüp her birine yazı (dikey panolarda döndürülmüş)
        int n = vertical ? 3 : 5;
        for (int i = 0; i < n; i++)
        {
            float a = i / (float)n, b = (i + 1) / (float)n;
            var seg = new GameObject($"Ad_{i}", typeof(RectTransform), typeof(Image));
            seg.transform.SetParent(board, false);
            var srt = (RectTransform)seg.transform;
            if (vertical) Stretch(srt, new Vector2(0f, a), new Vector2(1f, b));
            else Stretch(srt, new Vector2(a, 0f), new Vector2(b, 1f));
            var img = seg.GetComponent<Image>();
            img.color = (i + offset) % 2 == 0 ? new Color(0.1f, 0.38f, 0.92f, 1f) : new Color(0.06f, 0.27f, 0.75f, 1f);
            img.raycastTarget = false;

            var tgo = new GameObject("Text", typeof(RectTransform), typeof(Text));
            tgo.transform.SetParent(srt, false);
            var trt = (RectTransform)tgo.transform;
            trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.5f);
            trt.pivot = new Vector2(0.5f, 0.5f);
            var t = tgo.GetComponent<Text>();
            t.font = font;
            t.text = BoardTexts[(i + offset) % BoardTexts.Length];
            t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 8;
            t.resizeTextMaxSize = 26;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.raycastTarget = false;
            if (vertical)
            {
                // döndürülmüş yazı: genişlik parçanın yüksekliği kadar
                trt.localRotation = Quaternion.Euler(0f, 0f, 90f);
                trt.sizeDelta = new Vector2(1080f * (aMax.y - aMin.y) / n * 0.95f, 1920f * (aMax.x - aMin.x) * 0.9f);
            }
            else
            {
                trt.anchorMin = new Vector2(0.03f, 0.1f);
                trt.anchorMax = new Vector2(0.97f, 0.9f);
                trt.offsetMin = trt.offsetMax = Vector2.zero;
            }
        }
    }

    RectTransform Panel(string name, Vector2 aMin, Vector2 aMax, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);
        var rt = (RectTransform)go.transform;
        Stretch(rt, aMin, aMax);
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return rt;
    }

    static void Stretch(RectTransform rt, Vector2 aMin, Vector2 aMax)
    {
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    // ---------- Seyirci dokusu (koddan çizilir) ----------
    const int TW = 1024, TH = 256, Cols = 16, Rows = 4;

    static Texture2D cachedCrowd;

    static Texture2D CrowdTexture()
    {
        if (cachedCrowd != null) return cachedCrowd;
        var px = new Color[TW * TH];
        var rng = new System.Random(20);

        Color seatDark = new Color(0.16f, 0.2f, 0.3f), seatLight = new Color(0.22f, 0.27f, 0.38f), step = new Color(0.1f, 0.12f, 0.17f);
        Color[] shirts =
        {
            new Color(0.2f, 0.45f, 0.95f), new Color(0.2f, 0.45f, 0.95f), new Color(0.95f, 0.3f, 0.25f), new Color(0.95f, 0.3f, 0.25f),
            new Color(0.95f, 0.95f, 0.95f), new Color(1f, 0.8f, 0.15f), new Color(0.25f, 0.7f, 0.35f), new Color(0.15f, 0.15f, 0.2f),
        };
        Color[] skins = { new Color(0.98f, 0.84f, 0.7f), new Color(0.92f, 0.72f, 0.55f), new Color(0.75f, 0.53f, 0.36f), new Color(0.5f, 0.33f, 0.22f) };
        Color[] hairs = { new Color(0.15f, 0.1f, 0.06f), new Color(0.35f, 0.2f, 0.1f), new Color(0.85f, 0.7f, 0.35f), new Color(0.1f, 0.1f, 0.1f) };

        int cw = TW / Cols, ch = TH / Rows;
        // Basamaklar ve koltuk sıraları
        for (int y = 0; y < TH; y++)
        {
            int inRow = y % ch;
            for (int x = 0; x < TW; x++)
            {
                Color c = inRow < 6 ? step : ((x / cw) % 2 == 0 ? seatDark : seatLight);
                px[y * TW + x] = c;
            }
        }

        // Seyirciler: gövde (forma), kollar (bazen havada), baş, saç
        for (int r = 0; r < Rows; r++)
        for (int k = 0; k < Cols; k++)
        {
            float cx = k * cw + cw * 0.5f + (float)(rng.NextDouble() - 0.5) * 6f;
            float baseY = r * ch + 8f;
            var shirt = shirts[rng.Next(shirts.Length)];
            var skin = skins[rng.Next(skins.Length)];
            var hair = hairs[rng.Next(hairs.Length)];
            bool cheering = rng.NextDouble() < 0.35;

            Ellipse(px, cx, baseY + ch * 0.28f, cw * 0.34f, ch * 0.3f, shirt);                 // gövde
            if (cheering)
            {
                Capsule(px, cx - cw * 0.26f, baseY + ch * 0.42f, cx - cw * 0.36f, baseY + ch * 0.86f, cw * 0.07f, shirt);
                Capsule(px, cx + cw * 0.26f, baseY + ch * 0.42f, cx + cw * 0.36f, baseY + ch * 0.86f, cw * 0.07f, shirt);
                Disc(px, cx - cw * 0.36f, baseY + ch * 0.88f, cw * 0.075f, skin);
                Disc(px, cx + cw * 0.36f, baseY + ch * 0.88f, cw * 0.075f, skin);
            }
            float headY = baseY + ch * 0.66f, headR = cw * 0.2f;
            Disc(px, cx, headY, headR, skin);                                                  // baş
            Ellipse(px, cx, headY + headR * 0.55f, headR * 0.95f, headR * 0.5f, hair);         // saç
        }

        cachedCrowd = new Texture2D(TW, TH, TextureFormat.RGBA32, false)
        {
            name = "CrowdTexture",
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear,
        };
        cachedCrowd.SetPixels(px);
        cachedCrowd.Apply(false, true);
        return cachedCrowd;
    }

    static void Plot(Color[] px, int x, int y, Color c, float a)
    {
        x = ((x % TW) + TW) % TW;
        if (y < 0 || y >= TH) return;
        int i = y * TW + x;
        px[i] = Color.Lerp(px[i], c, a);
    }

    static void Disc(Color[] px, float cx, float cy, float r, Color c) => Ellipse(px, cx, cy, r, r, c);

    static void Ellipse(Color[] px, float cx, float cy, float rx, float ry, Color c)
    {
        for (int y = Mathf.FloorToInt(cy - ry - 1); y <= Mathf.CeilToInt(cy + ry + 1); y++)
        for (int x = Mathf.FloorToInt(cx - rx - 1); x <= Mathf.CeilToInt(cx + rx + 1); x++)
        {
            float dx = (x - cx) / rx, dy = (y - cy) / ry;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            float a = Mathf.Clamp01((1f - d) * Mathf.Min(rx, ry) + 0.5f);
            if (a > 0f) Plot(px, x, y, c, a);
        }
    }

    static void Capsule(Color[] px, float x0, float y0, float x1, float y1, float r, Color c)
    {
        var a = new Vector2(x0, y0); var b = new Vector2(x1, y1); var ab = b - a;
        float len2 = Mathf.Max(ab.sqrMagnitude, 0.001f);
        for (int y = Mathf.FloorToInt(Mathf.Min(y0, y1) - r - 1); y <= Mathf.CeilToInt(Mathf.Max(y0, y1) + r + 1); y++)
        for (int x = Mathf.FloorToInt(Mathf.Min(x0, x1) - r - 1); x <= Mathf.CeilToInt(Mathf.Max(x0, x1) + r + 1); x++)
        {
            var p = new Vector2(x, y);
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2);
            float d = Vector2.Distance(p, a + ab * t);
            float al = Mathf.Clamp01(r - d + 0.5f);
            if (al > 0f) Plot(px, x, y, c, al);
        }
    }
}

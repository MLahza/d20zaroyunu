using System.Collections.Generic;
using UnityEngine;

// Kart görselleri: her kart için koddan çizilen mini taktik şeması
// (saha, takım arkadaşları, rakipler, kaleci ve topun izlediği yol).
// Hücum yönü yukarı, kale üstte. Her görsel bir kez üretilip önbelleğe alınır.
public static class CardArt
{
    const int W = 384, H = 200;
    const float DotR = 9.5f;
    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static Sprite Get(CardData card, Color typeColor)
    {
        string key = card.cardName + "|" + card.cardType;
        if (cache.TryGetValue(key, out var s) && s != null) return s;

        var p = new Painter(typeColor);
        Draw(p, card.cardName, card.cardType);
        s = p.ToSprite(key);
        cache[key] = s;
        return s;
    }

    // u,v: 0-1 saha koordinatı (u sağa, v yukarı/kaleye doğru)
    static void Draw(Painter p, string name, CardType type)
    {
        switch (name)
        {
            // ---------- PAS ----------
            case "Geri Pas":
                p.Ground(.56f, .58f, .40f, .20f);
                p.Foe(.62f, .78f); p.Foe(.42f, .74f);
                p.Mate(.56f, .58f); p.Mate(.40f, .20f);
                p.BallNear(.56f, .58f, .40f, .20f);
                break;
            case "Kısa Pas":
                p.Ground(.34f, .36f, .62f, .50f);
                p.Foe(.52f, .68f); p.Foe(.70f, .74f);
                p.Mate(.34f, .36f); p.Mate(.62f, .50f);
                p.BallNear(.34f, .36f, .62f, .50f);
                break;
            case "Göğüs Kontrolü":
                p.Air(.16f, .24f, .26f, 1.0f, .50f, .62f);
                p.Foe(.64f, .74f); p.Foe(.34f, .80f);
                p.Mate(.50f, .62f);
                p.BallNear(.50f, .62f, .50f, .30f);
                break;
            case "Uzun Pas":
                p.Air(.20f, .16f, .34f, 1.0f, .74f, .80f);
                p.Foe(.48f, .52f); p.Foe(.62f, .60f); p.Foe(.86f, .70f);
                p.Mate(.20f, .16f); p.Mate(.74f, .80f);
                p.BallNear(.20f, .16f, .34f, 1.0f);
                break;
            case "Çapraz Pas":
                p.Air(.12f, .42f, .50f, .66f, .88f, .46f);
                p.Foe(.44f, .38f); p.Foe(.60f, .34f); p.Foe(.66f, .70f);
                p.Mate(.12f, .42f); p.Mate(.88f, .46f);
                p.BallNear(.12f, .42f, .50f, .66f);
                break;
            case "Ara Pası":
                p.Run(.74f, .46f, .60f, .80f);
                p.Ground(.40f, .30f, .60f, .80f);
                p.Foe(.45f, .60f); p.Foe(.70f, .60f); p.Keeper(.50f, .94f);
                p.Mate(.40f, .30f); p.Mate(.60f, .80f);
                p.BallNear(.40f, .30f, .60f, .80f);
                break;
            case "Duvar Pası":
                p.Run(.32f, .30f, .40f, .76f);
                p.Ground(.32f, .30f, .62f, .50f);
                p.Ground(.62f, .50f, .44f, .82f, 0f);
                p.Foe(.45f, .50f); p.Foe(.70f, .76f);
                p.Mate(.32f, .30f); p.Mate(.62f, .50f);
                p.BallNear(.32f, .30f, .62f, .50f);
                break;

            // ---------- ASİST ----------
            case "Kanat Ortası":
                p.Air(.90f, .55f, .82f, 1.08f, .50f, .84f);
                p.Foe(.42f, .80f); p.Foe(.62f, .76f); p.Keeper(.48f, .94f);
                p.Mate(.90f, .55f); p.Mate(.50f, .84f);
                p.BallNear(.90f, .55f, .82f, 1.08f);
                break;
            case "Kafa Pası":
                p.Air(.14f, .38f, .18f, .90f, .42f, .66f);
                p.Air(.42f, .66f, .52f, .82f, .62f, .82f);
                p.Foe(.50f, .56f); p.Foe(.72f, .70f); p.Keeper(.52f, .94f);
                p.Mate(.42f, .66f); p.Mate(.62f, .82f);
                p.Ball(.14f, .38f);
                break;
            case "Topuk Pası":
                p.Run(.38f, .44f, .36f, .70f);
                p.Ground(.55f, .62f, .38f, .44f);
                p.Foe(.56f, .80f); p.Foe(.70f, .56f);
                p.Mate(.55f, .62f); p.Mate(.38f, .44f);
                p.BallNear(.55f, .62f, .38f, .44f);
                break;
            case "Yerden Orta":
                p.Run(.48f, .54f, .50f, .72f);
                p.Ground(.84f, .88f, .50f, .74f);
                p.Foe(.62f, .88f); p.Foe(.42f, .86f); p.Keeper(.52f, .95f);
                p.Mate(.84f, .88f); p.Mate(.50f, .74f);
                p.BallNear(.84f, .88f, .50f, .74f);
                break;
            case "Gol Pası":
                p.Ground(.45f, .46f, .56f, .82f);
                p.Foe(.34f, .66f); p.Foe(.68f, .64f); p.Keeper(.50f, .94f);
                p.Mate(.45f, .46f); p.Mate(.56f, .82f);
                p.BallNear(.45f, .46f, .56f, .82f);
                break;

            // ---------- ATAK ----------
            case "Uzaktan Şut":
                p.Shot(.50f, .30f, .565f, .985f);
                p.Foe(.42f, .62f); p.Foe(.62f, .66f); p.Keeper(.47f, .93f);
                p.Mate(.50f, .30f);
                p.BallNear(.50f, .30f, .565f, .985f);
                break;
            case "Plase Şut":
                p.Shot(.40f, .76f, .435f, .985f);
                p.Foe(.30f, .86f); p.Foe(.58f, .74f); p.Keeper(.55f, .93f);
                p.Mate(.40f, .76f);
                p.BallNear(.40f, .76f, .435f, .985f);
                break;
            case "Kafa Vuruşu":
                p.Air(.92f, .60f, .86f, 1.08f, .50f, .84f);
                p.Shot(.50f, .84f, .555f, .985f);
                p.Foe(.40f, .80f); p.Foe(.66f, .74f); p.Keeper(.45f, .93f);
                p.Mate(.50f, .84f);
                p.Ball(.92f, .60f);
                break;
            case "Tek Vuruş":
                p.Ground(.16f, .64f, .48f, .82f);
                p.Shot(.48f, .82f, .43f, .985f);
                p.Foe(.62f, .80f); p.Foe(.34f, .84f); p.Keeper(.57f, .93f);
                p.Mate(.16f, .64f); p.Mate(.48f, .82f);
                p.BallNear(.16f, .64f, .48f, .82f);
                break;
            case "Vole":
                p.Air(.86f, .48f, .82f, 1.0f, .47f, .80f);
                p.Shot(.47f, .80f, .565f, .985f);
                p.Foe(.58f, .76f); p.Foe(.36f, .72f); p.Keeper(.44f, .93f);
                p.Mate(.86f, .48f); p.Mate(.47f, .80f);
                p.BallNear(.86f, .48f, .82f, 1.0f);
                break;
            case "Aşırtma":
                p.Air(.50f, .66f, .60f, 1.16f, .53f, .985f, 0f);
                p.Foe(.36f, .70f); p.Foe(.66f, .62f); p.Keeper(.51f, .83f);
                p.Mate(.50f, .66f);
                p.Burst(.53f, .985f);
                p.BallNear(.50f, .66f, .60f, 1.16f);
                break;
            case "Röveşata":
                p.Air(.16f, .66f, .24f, 1.0f, .50f, .80f);
                p.Shot(.50f, .80f, .45f, .985f);
                p.Arc(.50f, .80f, 17f, 30f, 300f);
                p.Foe(.62f, .78f); p.Foe(.36f, .76f); p.Keeper(.58f, .93f);
                p.Mate(.50f, .80f);
                p.Ball(.16f, .66f);
                break;

            // ---------- OLUMSUZ ----------
            case "Ofsayt":
                p.OffsideLine(.70f);
                p.Ground(.40f, .38f, .62f, .82f);
                p.Foe(.28f, .70f); p.Foe(.50f, .70f); p.Foe(.76f, .70f); p.Keeper(.50f, .95f);
                p.Mate(.40f, .38f); p.Mate(.62f, .82f);
                p.Flag(.93f, .62f);
                p.BallNear(.40f, .38f, .62f, .82f);
                break;
            case "Faul":
                p.Run(.38f, .30f, .49f, .53f);
                p.Foe(.30f, .72f); p.Foe(.57f, .60f);
                p.Mate(.50f, .55f);
                p.XMark(.535f, .70f);
                p.Ball(.44f, .66f);
                break;
            case "Sarı Kart":
                p.Foe(.48f, .58f); p.Foe(.24f, .74f);
                p.Mate(.34f, .48f);
                p.CardIcon(.72f, .52f, new Color(1f, 0.85f, 0.1f), -12f);
                break;
            case "Kırmızı Kart":
                p.Run(.36f, .52f, .10f, .14f);
                p.Foe(.52f, .64f); p.Foe(.24f, .78f);
                p.Mate(.36f, .52f);
                p.CardIcon(.72f, .52f, new Color(0.9f, 0.12f, 0.12f), 10f);
                break;
            case "Kötü Kontrol":
                p.Ground(.46f, .60f, .64f, .70f, DotR + 3f);
                p.Counter(.66f, .70f, .56f, .10f);
                p.Foe(.66f, .72f); p.Foe(.30f, .76f);
                p.Mate(.46f, .60f); p.Mate(.24f, .40f);
                p.Ball(.61f, .69f);
                break;
            case "Araya Girme":
                p.Ground(.30f, .48f, .70f, .64f);
                p.Counter(.50f, .60f, .42f, .16f);
                p.Foe(.50f, .58f); p.Foe(.62f, .78f); p.Foe(.34f, .74f);
                p.Mate(.30f, .48f); p.Mate(.70f, .64f);
                p.XMark(.56f, .70f);
                p.Ball(.53f, .57f);
                break;
            case "Top Kapma":
                p.Run(.30f, .78f, .46f, .64f);
                p.Run(.72f, .80f, .56f, .66f);
                p.Run(.52f, .92f, .51f, .72f);
                p.Counter(.51f, .55f, .44f, .12f);
                p.Foe(.46f, .64f); p.Foe(.56f, .66f); p.Foe(.51f, .72f);
                p.Mate(.51f, .58f);
                p.Ball(.47f, .55f);
                break;
            case "Sakatlık":
                p.Foe(.40f, .70f); p.Foe(.74f, .62f);
                p.Mate(.52f, .52f);
                p.MedCross(.64f, .66f);
                p.Ball(.28f, .42f);
                break;

            // ---------- DURAN TOP ----------
            case "Korner":
                p.Air(.97f, .97f, .78f, .70f, .50f, .86f);
                p.Foe(.44f, .84f); p.Foe(.58f, .80f); p.Foe(.40f, .74f); p.Keeper(.50f, .94f);
                p.Mate(.50f, .86f); p.Mate(.62f, .70f);
                p.CornerFlag(.985f, .985f);
                p.Ball(.965f, .955f);
                break;
            case "Kısa Korner":
                p.Ground(.965f, .955f, .82f, .80f);
                p.Foe(.86f, .70f); p.Foe(.56f, .82f); p.Keeper(.50f, .94f);
                p.Mate(.82f, .80f); p.Mate(.52f, .72f);
                p.CornerFlag(.985f, .985f);
                p.Ball(.965f, .955f);
                break;
            case "Serbest Vuruş":
                p.Air(.42f, .58f, .38f, 1.08f, .56f, .985f, 0f);
                p.Foe(.46f, .74f); p.Foe(.51f, .745f); p.Foe(.56f, .75f); p.Keeper(.48f, .93f);
                p.Mate(.42f, .52f);
                p.Burst(.56f, .985f);
                p.Ball(.42f, .58f);
                break;
            case "Serbest Vuruş Ortası":
                p.Air(.24f, .58f, .30f, 1.0f, .56f, .86f);
                p.Foe(.32f, .70f); p.Foe(.36f, .72f); p.Foe(.48f, .84f); p.Keeper(.50f, .94f);
                p.Mate(.24f, .52f); p.Mate(.56f, .86f);
                p.Ball(.24f, .58f);
                break;
            case "Kısa Serbest Vuruş":
                p.Ground(.46f, .58f, .62f, .56f);
                p.Foe(.46f, .74f); p.Foe(.51f, .745f); p.Foe(.56f, .75f); p.Keeper(.48f, .93f);
                p.Mate(.44f, .52f); p.Mate(.62f, .56f);
                p.Ball(.46f, .58f);
                break;
            case "Serbest Vuruş Pası":
                p.Ground(.46f, .58f, .86f, .70f);
                p.Foe(.46f, .74f); p.Foe(.51f, .745f); p.Foe(.56f, .75f); p.Keeper(.48f, .93f);
                p.Mate(.44f, .52f); p.Mate(.86f, .70f);
                p.Ball(.46f, .58f);
                break;
            case "Penaltı":
                p.Shot(.50f, .80f, .44f, .985f);
                p.Foe(.30f, .66f); p.Foe(.70f, .66f); p.Keeper(.53f, .95f);
                p.Mate(.50f, .74f); p.Mate(.40f, .64f);
                p.Ball(.50f, .80f);
                break;
            case "Taç Atışı":
                p.Air(.97f, .50f, .90f, .62f, .78f, .56f);
                p.Foe(.80f, .70f); p.Foe(.62f, .48f);
                p.Mate(.97f, .50f); p.Mate(.78f, .56f);
                p.Ball(.97f, .56f);
                break;
            case "Uzun Taç":
                p.Air(.97f, .72f, .80f, 1.05f, .52f, .86f);
                p.Foe(.46f, .82f); p.Foe(.60f, .80f); p.Keeper(.50f, .94f);
                p.Mate(.97f, .72f); p.Mate(.52f, .86f);
                p.Ball(.97f, .78f);
                break;

            // Tanımsız kart: türüne göre genel şema
            default:
                switch (type)
                {
                    case CardType.Assist:
                        p.Air(.86f, .56f, .80f, 1.05f, .50f, .82f);
                        p.Foe(.44f, .78f); p.Keeper(.50f, .94f);
                        p.Mate(.86f, .56f); p.Mate(.50f, .82f);
                        p.BallNear(.86f, .56f, .80f, 1.05f);
                        break;
                    case CardType.Attack:
                    case CardType.Shot:
                        p.Shot(.50f, .70f, .55f, .985f);
                        p.Foe(.40f, .74f); p.Keeper(.47f, .93f);
                        p.Mate(.50f, .70f);
                        p.BallNear(.50f, .70f, .55f, .985f);
                        break;
                    case CardType.Foul:
                        p.Foe(.56f, .60f);
                        p.Mate(.48f, .54f);
                        p.XMark(.52f, .70f);
                        break;
                    default:
                        p.Ground(.36f, .38f, .64f, .56f);
                        p.Foe(.52f, .70f);
                        p.Mate(.36f, .38f); p.Mate(.64f, .56f);
                        p.BallNear(.36f, .38f, .64f, .56f);
                        break;
                }
                break;
        }
    }

    class Painter
    {
        readonly Color[] px = new Color[W * H];
        readonly Color mate;
        readonly List<System.Action> overlay = new List<System.Action>();   // oyuncu/top: çizgilerin üstüne

        static readonly Color FoeCol = new Color(0.12f, 0.12f, 0.16f);
        static readonly Color FoeRing = new Color(0.75f, 0.75f, 0.8f);
        static readonly Color KeeperCol = new Color(1f, 0.8f, 0.15f);
        static readonly Color PathCol = Color.white;
        static readonly Color ShotCol = new Color(1f, 0.92f, 0.35f);
        static readonly Color RunCol = new Color(1f, 1f, 1f, 0.55f);
        const float BallR = 5f;

        public Painter(Color typeColor)
        {
            mate = Color.Lerp(typeColor, Color.white, 0.15f);

            // Çim (yatay şeritler, kart türü renginden hafif ton)
            var g1 = Color.Lerp(new Color(0.14f, 0.48f, 0.2f), typeColor, 0.12f);
            var g2 = Color.Lerp(new Color(0.11f, 0.41f, 0.17f), typeColor, 0.12f);
            for (int y = 0; y < H; y++)
            {
                var c = (y / 25) % 2 == 0 ? g1 : g2;
                for (int x = 0; x < W; x++) px[y * W + x] = c;
            }

            // Saha çizgileri
            var lc = new Color(1f, 1f, 1f, 0.5f);
            RectOutline(.26f, .74f, .72f, 1.02f, 2f, lc);   // ceza sahası
            RectOutline(.40f, .60f, .90f, 1.02f, 2f, lc);   // kale alanı
            Seg(P(0f, .05f), P(1f, .05f), 2f, lc);           // orta çizgi
            Arc(.5f, .05f, 44f, 0f, 180f, 2f, lc);            // orta yuvarlak (üst yarısı)
            FillRect(.42f, .58f, .975f, 1f, Color.white);     // kale
        }

        static Vector2 P(float u, float v) => new Vector2(u * (W - 1), v * (H - 1));

        // ----- Yüksek seviye: kart şemaları -----
        public void Ground(float u0, float v0, float u1, float v1, float trim = DotR + 3f)
            => Path(new List<Vector2> { P(u0, v0), P(u1, v1) }, 3.2f, PathCol, 0f, trim, true);

        public void Air(float u0, float v0, float cu, float cv, float u1, float v1, float trim = DotR + 3f)
            => Path(Quad(P(u0, v0), P(cu, cv), P(u1, v1)), 3f, PathCol, 9f, trim, true);

        public void Shot(float u0, float v0, float u1, float v1)
        {
            Path(new List<Vector2> { P(u0, v0), P(u1, v1) }, 4f, ShotCol, 0f, 0f, true);
            Burst(u1, v1);
        }

        public void Run(float u0, float v0, float u1, float v1)
            => Path(new List<Vector2> { P(u0, v0), P(u1, v1) }, 2f, RunCol, 4f, DotR + 2f, true);

        public void Mate(float u, float v) => overlay.Add(() => Player(P(u, v), mate, Color.white));
        public void Foe(float u, float v) => overlay.Add(() => Player(P(u, v), FoeCol, FoeRing));
        public void Keeper(float u, float v) => overlay.Add(() => Player(P(u, v), KeeperCol, new Color(0.2f, 0.2f, 0.2f)));

        public void Ball(float u, float v) => overlay.Add(() => BallAt(P(u, v)));

        public void BallNear(float u0, float v0, float u1, float v1)
        {
            Vector2 a = P(u0, v0), d = (P(u1, v1) - a).normalized;
            overlay.Add(() => BallAt(a + d * (DotR + BallR + 1f)));
        }

        public void Burst(float u, float v)
        {
            Vector2 c = P(u, v);
            overlay.Add(() =>
            {
                for (int i = 0; i < 8; i++)
                {
                    float ang = i * Mathf.PI / 4f + 0.2f;
                    var d = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                    Seg(c + d * 6f, c + d * 13f, 2.2f, ShotCol);
                }
            });
        }

        // Oyuncu etrafında dönme yayı (röveşata)
        public void Arc(float u, float v, float r, float a0, float a1)
        {
            Vector2 c = P(u, v);
            overlay.Add(() =>
            {
                var pts = ArcPoints(c, r, a0, a1);
                Path(pts, 2.2f, ShotCol, 0f, 0f, true);
            });
        }


        // ----- Olumsuz kart öğeleri -----
        public void OffsideLine(float v)
            => Path(new List<Vector2> { P(0.02f, v), P(0.98f, v) }, 2f, new Color(1f, 0.85f, 0.2f, 0.85f), 7f, 0f, false);

        public void Counter(float u0, float v0, float u1, float v1)
            => Path(new List<Vector2> { P(u0, v0), P(u1, v1) }, 4f, new Color(1f, 0.3f, 0.25f), 0f, DotR + 3f, true);

        public void Flag(float u, float v)
        {
            Vector2 b = P(u, v);
            overlay.Add(() =>
            {
                Seg(b, b + new Vector2(0f, 38f), 2.6f, new Color(0.85f, 0.85f, 0.85f));
                Vector2 t = b + new Vector2(0f, 38f);
                FillPoly(new[] { t, t + new Vector2(-24f, 0f), t + new Vector2(-24f, -16f), t + new Vector2(0f, -16f) }, new Color(1f, 0.85f, 0.1f));
                FillPoly(new[] { t, t + new Vector2(-24f, -16f), t + new Vector2(0f, -16f) }, new Color(0.9f, 0.15f, 0.15f));
            });
        }

        public void CornerFlag(float u, float v)
        {
            Vector2 b = P(u, v) + new Vector2(0f, -26f);
            overlay.Add(() =>
            {
                Seg(b, b + new Vector2(0f, 24f), 2.2f, new Color(0.9f, 0.9f, 0.9f));
                Vector2 t = b + new Vector2(0f, 24f);
                FillPoly(new[] { t, t + new Vector2(-14f, -5f), t + new Vector2(0f, -10f) }, new Color(1f, 0.85f, 0.1f));
            });
        }

        public void XMark(float u, float v)
        {
            Vector2 c = P(u, v);
            overlay.Add(() =>
            {
                var red = new Color(1f, 0.2f, 0.2f);
                Seg(c + new Vector2(-9f, -9f), c + new Vector2(9f, 9f), 4.5f, red);
                Seg(c + new Vector2(-9f, 9f), c + new Vector2(9f, -9f), 4.5f, red);
            });
        }

        public void CardIcon(float u, float v, Color col, float angleDeg)
        {
            Vector2 c = P(u, v);
            overlay.Add(() =>
            {
                float a = angleDeg * Mathf.Deg2Rad;
                Vector2 ax = new Vector2(Mathf.Cos(a), Mathf.Sin(a)), ay = new Vector2(-ax.y, ax.x);
                Vector2[] Corners(Vector2 o, float hw, float hh) => new[]
                    { o - ax * hw - ay * hh, o + ax * hw - ay * hh, o + ax * hw + ay * hh, o - ax * hw + ay * hh };
                FillPoly(Corners(c + new Vector2(3f, -3f), 22f, 31f), new Color(0f, 0f, 0f, 0.4f));
                FillPoly(Corners(c, 22f, 31f), new Color(0.1f, 0.1f, 0.1f));
                FillPoly(Corners(c, 20f, 29f), col);
            });
        }

        public void MedCross(float u, float v)
        {
            Vector2 c = P(u, v);
            overlay.Add(() =>
            {
                Disc(c, 19f, new Color(0f, 0f, 0f, 0.35f), new Vector2(2f, -2f));
                Disc(c, 18f, Color.white, Vector2.zero);
                var red = new Color(0.9f, 0.15f, 0.15f);
                FillPoly(new[] { c + new Vector2(-4f, -12f), c + new Vector2(4f, -12f), c + new Vector2(4f, 12f), c + new Vector2(-4f, 12f) }, red);
                FillPoly(new[] { c + new Vector2(-12f, -4f), c + new Vector2(12f, -4f), c + new Vector2(12f, 4f), c + new Vector2(-12f, 4f) }, red);
            });
        }

        // Dışbükey çokgen, kenarları yumuşatılmış
        void FillPoly(Vector2[] pts, Color c)
        {
            float area = 0f;
            for (int i = 0; i < pts.Length; i++)
            {
                Vector2 a = pts[i], b = pts[(i + 1) % pts.Length];
                area += a.x * b.y - b.x * a.y;
            }
            float sign = area >= 0f ? 1f : -1f;

            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            foreach (var p in pts) { minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x); minY = Mathf.Min(minY, p.y); maxY = Mathf.Max(maxY, p.y); }
            int x0 = Mathf.Max(0, Mathf.FloorToInt(minX - 1)), x1 = Mathf.Min(W - 1, Mathf.CeilToInt(maxX + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(minY - 1)), y1 = Mathf.Min(H - 1, Mathf.CeilToInt(maxY + 1));

            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    var q = new Vector2(x, y);
                    float dmin = float.MaxValue;
                    for (int i = 0; i < pts.Length; i++)
                    {
                        Vector2 a = pts[i], e = (pts[(i + 1) % pts.Length] - a).normalized;
                        float d = sign * (e.x * (q.y - a.y) - e.y * (q.x - a.x));
                        if (d < dmin) dmin = d;
                    }
                    float cov = Mathf.Clamp01(dmin + 0.5f);
                    if (cov > 0f) Blend(x, y, c, cov);
                }
        }

        // ----- Çizim yardımcıları -----
        void Player(Vector2 c, Color fill, Color ring)
        {
            Disc(c, DotR + 2f, new Color(0f, 0f, 0f, 0.35f), new Vector2(1.5f, -1.5f));   // gölge
            Disc(c, DotR + 1.6f, ring, Vector2.zero);
            Disc(c, DotR - 0.6f, fill, Vector2.zero);
        }

        void BallAt(Vector2 c)
        {
            Disc(c, BallR + 1.4f, Color.black, Vector2.zero);
            Disc(c, BallR, Color.white, Vector2.zero);
        }

        void Path(List<Vector2> pts, float th, Color c, float dash, float trimEnd, bool arrow)
        {
            if (trimEnd > 0f) pts = TrimEnd(pts, trimEnd);
            if (pts.Count < 2) return;

            float run = 0f;
            for (int i = 0; i < pts.Count - 1; i++)
            {
                Vector2 a = pts[i], b = pts[i + 1];
                float len = Vector2.Distance(a, b);
                if (dash <= 0f) { Seg(a, b, th, c); run += len; continue; }

                // kesikli çizgi: dash açık, dash*0.8 kapalı
                float t = 0f;
                while (t < len)
                {
                    float period = dash * 1.8f;
                    float phase = (run + t) % period;
                    float step;
                    if (phase < dash)
                    {
                        step = Mathf.Min(dash - phase, len - t);
                        Seg(Vector2.Lerp(a, b, t / len), Vector2.Lerp(a, b, (t + step) / len), th, c);
                    }
                    else step = Mathf.Min(period - phase, len - t);
                    t += Mathf.Max(step, 0.01f);
                }
                run += len;
            }

            if (arrow)
            {
                Vector2 end = pts[pts.Count - 1];
                Vector2 dir = (end - pts[Mathf.Max(0, pts.Count - 3)]).normalized;
                if (dir == Vector2.zero) return;
                Vector2 n = new Vector2(-dir.y, dir.x);
                float L = 6f + th * 2f;
                var arrowCol = new Color(c.r, c.g, c.b, Mathf.Max(c.a, 0.8f));
                Seg(end, end - dir * L + n * L * 0.6f, th, arrowCol);
                Seg(end, end - dir * L - n * L * 0.6f, th, arrowCol);
            }
        }

        static List<Vector2> Quad(Vector2 a, Vector2 ctrl, Vector2 b, int n = 28)
        {
            var list = new List<Vector2>(n + 1);
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n, u = 1f - t;
                list.Add(u * u * a + 2f * u * t * ctrl + t * t * b);
            }
            return list;
        }

        static List<Vector2> ArcPoints(Vector2 c, float r, float a0, float a1, int n = 32)
        {
            var list = new List<Vector2>(n + 1);
            for (int i = 0; i <= n; i++)
            {
                float a = Mathf.Lerp(a0, a1, i / (float)n) * Mathf.Deg2Rad;
                list.Add(c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r);
            }
            return list;
        }

        static List<Vector2> TrimEnd(List<Vector2> pts, float amount)
        {
            var list = new List<Vector2>(pts);
            while (list.Count >= 2 && amount > 0f)
            {
                Vector2 a = list[list.Count - 2], b = list[list.Count - 1];
                float len = Vector2.Distance(a, b);
                if (len > amount) { list[list.Count - 1] = Vector2.Lerp(b, a, amount / len); break; }
                amount -= len;
                list.RemoveAt(list.Count - 1);
            }
            return list;
        }

        void Arc(float u, float v, float r, float a0, float a1, float th, Color c)
        {
            var pts = ArcPoints(P(u, v), r, a0, a1, 48);
            for (int i = 0; i < pts.Count - 1; i++) Seg(pts[i], pts[i + 1], th, c);
        }

        void RectOutline(float u0, float u1, float v0, float v1, float th, Color c)
        {
            Vector2 a = P(u0, v0), b = P(u1, v0), d = P(u0, v1), e = P(u1, v1);
            Seg(a, b, th, c); Seg(a, d, th, c); Seg(b, e, th, c); Seg(d, e, th, c);
        }

        void FillRect(float u0, float u1, float v0, float v1, Color c)
        {
            Vector2 a = P(u0, v0), b = P(u1, v1);
            for (int y = Mathf.Max(0, (int)a.y); y <= Mathf.Min(H - 1, (int)b.y); y++)
                for (int x = Mathf.Max(0, (int)a.x); x <= Mathf.Min(W - 1, (int)b.x); x++)
                    Blend(x, y, c, 1f);
        }

        // Kalın, kenarı yumuşatılmış doğru parçası
        void Seg(Vector2 a, Vector2 b, float th, Color c)
        {
            float hw = th * 0.5f;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - hw - 1));
            int x1 = Mathf.Min(W - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + hw + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - hw - 1));
            int y1 = Mathf.Min(H - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + hw + 1));
            Vector2 ab = b - a;
            float len2 = Mathf.Max(ab.sqrMagnitude, 1e-4f);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    var p = new Vector2(x, y);
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2);
                    float d = Vector2.Distance(p, a + ab * t);
                    float cov = Mathf.Clamp01(hw - d + 0.5f);
                    if (cov > 0f) Blend(x, y, c, cov);
                }
        }

        void Disc(Vector2 c, float r, Color col, Vector2 offset)
        {
            c += offset;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(c.x - r - 1)), x1 = Mathf.Min(W - 1, Mathf.CeilToInt(c.x + r + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(c.y - r - 1)), y1 = Mathf.Min(H - 1, Mathf.CeilToInt(c.y + r + 1));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), c);
                    float cov = Mathf.Clamp01(r - d + 0.5f);
                    if (cov > 0f) Blend(x, y, col, cov);
                }
        }

        void Blend(int x, int y, Color c, float cov)
        {
            int i = y * W + x;
            float t = c.a * cov;
            var d = px[i];
            px[i] = new Color(d.r + (c.r - d.r) * t, d.g + (c.g - d.g) * t, d.b + (c.b - d.b) * t, 1f);
        }

        public Sprite ToSprite(string name)
        {
            foreach (var a in overlay) a();
            overlay.Clear();

            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false)
            {
                name = "CardArt_" + name,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };
            tex.SetPixels(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 3B görünümlü D20: ikosahedron her karede döndürülüp UI mesh'i olarak çizilir.
// Futbol topu deseni: her yüzün köşe üçgenleri siyah (köşelerde 5'li siyah beşgenler oluşur), ortası beyaz altıgen.
// Yönelimi ThrowableDice2D sürer: yuvarlanırken hız yönünde döner, durunca bir yüzü öne çevirir.
public class D20Ball3D : MaskableGraphic
{
    public Quaternion orientation = Quaternion.identity;
    public float seamWidth = 1.6f;

    static readonly Vector3 LightDir = new Vector3(-0.45f, 0.6f, -0.65f).normalized;   // sol üst önden ışık
    static readonly Color White = new Color(0.97f, 0.97f, 0.97f, 1f);
    static readonly Color Black = new Color(0.07f, 0.07f, 0.08f, 1f);
    static readonly Color Seam = new Color(0.35f, 0.35f, 0.38f, 1f);
    const float Perspective = 5f;   // küçük perspektif: yakın yüzler biraz büyük görünür

    static Vector3[] verts;
    static int[,] faces;

    public static int FaceCount => 20;

    static void Init()
    {
        if (verts != null) return;
        float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
        var v = new List<Vector3>
        {
            new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
            new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
            new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1),
        };
        verts = new Vector3[v.Count];
        for (int i = 0; i < v.Count; i++) verts[i] = v[i].normalized;
        faces = new int[,]
        {
            {0,11,5},{0,5,1},{0,1,7},{0,7,10},{0,10,11},
            {1,5,9},{5,11,4},{11,10,2},{10,7,6},{7,1,8},
            {3,9,4},{3,4,2},{3,2,6},{3,6,8},{3,8,9},
            {4,9,5},{2,4,11},{6,2,10},{8,6,7},{9,8,1},
        };
    }

    public static Vector3 FaceNormal(int f)
    {
        Init();
        return ((verts[faces[f, 0]] + verts[faces[f, 1]] + verts[faces[f, 2]]) / 3f).normalized;
    }

    // Ekrana en çok bakan yüzü tam öne (izleyiciye, -z) çeviren yönelim
    public Quaternion FrontFaceTarget()
    {
        Init();
        int best = 0;
        float bestZ = float.MaxValue;
        for (int f = 0; f < FaceCount; f++)
        {
            float z = (orientation * FaceNormal(f)).z;
            if (z < bestZ) { bestZ = z; best = f; }
        }
        Vector3 n = orientation * FaceNormal(best);
        return Quaternion.FromToRotation(n, Vector3.back) * orientation;
    }

    // Topu ekran düzleminde verilen hızla (piksel/sn) yuvarlar, z ekseninde de döndürür.
    public void Roll(Vector2 velocityPx, float spinDeg, float dt)
    {
        float radius = Radius;
        if (radius <= 0f) return;
        float speed = velocityPx.magnitude;
        if (speed > 0.01f)
        {
            // öne bakan nokta hız yönünde ilerlesin: eksen = (vy, -vx, 0)
            Vector3 axis = new Vector3(velocityPx.y, -velocityPx.x, 0f) / speed;
            orientation = Quaternion.AngleAxis(speed * dt / radius * Mathf.Rad2Deg, axis) * orientation;
        }
        if (Mathf.Abs(spinDeg) > 0.001f) orientation = Quaternion.AngleAxis(spinDeg, Vector3.forward) * orientation;
        SetVerticesDirty();
    }

    public void SetOrientation(Quaternion q)
    {
        orientation = q;
        SetVerticesDirty();
    }

    float Radius
    {
        get { var r = rectTransform.rect; return Mathf.Min(r.width, r.height) * 0.5f * 0.92f; }
    }

    Vector2 Project(Vector3 p, float radius, Vector2 c)
    {
        float k = Perspective / (Perspective + p.z);   // z < 0 izleyiciye yakın
        return c + new Vector2(p.x, p.y) * radius * k;
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Init();
        float radius = Radius;
        Vector2 c = rectTransform.rect.center;

        var rv = new Vector3[verts.Length];
        for (int i = 0; i < verts.Length; i++) rv[i] = orientation * verts[i];

        for (int f = 0; f < FaceCount; f++)
        {
            Vector3 a = rv[faces[f, 0]], b = rv[faces[f, 1]], d = rv[faces[f, 2]];
            Vector3 n = ((a + b + d) / 3f).normalized;
            if (n.z >= 0f) continue;   // arka yüz

            float light = 0.42f + 0.58f * Mathf.Clamp01(Vector3.Dot(n, LightDir));
            Color w = Mul(White, light), k = Mul(Black, 0.6f + 0.4f * light), s = Mul(Seam, light);

            Vector2 A = Project(a, radius, c), B = Project(b, radius, c), D = Project(d, radius, c);
            Vector2 ab1 = Vector2.Lerp(A, B, 1f / 3f), ab2 = Vector2.Lerp(A, B, 2f / 3f);
            Vector2 bd1 = Vector2.Lerp(B, D, 1f / 3f), bd2 = Vector2.Lerp(B, D, 2f / 3f);
            Vector2 da1 = Vector2.Lerp(D, A, 1f / 3f), da2 = Vector2.Lerp(D, A, 2f / 3f);
            Vector2 center = (A + B + D) / 3f;

            // ortadaki beyaz altıgen
            Vector2[] hex = { ab1, ab2, bd1, bd2, da1, da2 };
            int ci = vh.currentVertCount;
            vh.AddVert(center, w, Vector2.zero);
            foreach (var p in hex) vh.AddVert(p, w, Vector2.zero);
            for (int i = 0; i < 6; i++) vh.AddTriangle(ci, ci + 1 + i, ci + 1 + (i + 1) % 6);

            // köşelerde siyah üçgenler (komşu yüzlerle birlikte siyah beşgen)
            Tri(vh, A, ab1, da2, k);
            Tri(vh, B, bd1, ab2, k);
            Tri(vh, D, da1, bd2, k);

            // dikiş çizgileri: altıgen kenarları
            for (int i = 0; i < 6; i++) Line(vh, hex[i], hex[(i + 1) % 6], seamWidth, s);
        }
    }

    Color Mul(Color c, float k) => new Color(c.r * k * color.r, c.g * k * color.g, c.b * k * color.b, c.a * color.a);

    static void Tri(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Color col)
    {
        int i = vh.currentVertCount;
        vh.AddVert(a, col, Vector2.zero);
        vh.AddVert(b, col, Vector2.zero);
        vh.AddVert(c, col, Vector2.zero);
        vh.AddTriangle(i, i + 1, i + 2);
    }

    static void Line(VertexHelper vh, Vector2 a, Vector2 b, float width, Color col)
    {
        Vector2 dir = b - a;
        if (dir.sqrMagnitude < 0.0001f) return;
        Vector2 n = new Vector2(-dir.y, dir.x).normalized * (width * 0.5f);
        int i = vh.currentVertCount;
        vh.AddVert(a + n, col, Vector2.zero);
        vh.AddVert(b + n, col, Vector2.zero);
        vh.AddVert(b - n, col, Vector2.zero);
        vh.AddVert(a - n, col, Vector2.zero);
        vh.AddTriangle(i, i + 1, i + 2);
        vh.AddTriangle(i, i + 2, i + 3);
    }
}

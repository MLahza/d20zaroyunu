using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ThrowableDice2D : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform area;
    public Text valueText;
    public MatchTurnManager manager;

    public float pixelsPerUnit = 100f;
    public float wallThickness = 1f;
    public float followGain = 25f;
    public float maxHoldSpeed = 40f;
    public float throwBoost = 1.3f;
    public float minThrowSpeed = 3f;
    public float maxThrowSpeed = 28f;
    public float torqueImpulse = 10f;
    public float linearDamping = 1.5f;

    public event Action OnThrown;
    public event Action OnResolved;

    public bool Locked { get; private set; } = true;
    public bool IsRolling => rolling;
    public bool Presenting { get; private set; }   // sonuç gösterimi: zar ortada büyütülmüş, gri değil

    static readonly Color UnlockedColor = Color.white;
    static readonly Color LockedColor = new Color(0.5f, 0.5f, 0.5f, 1f);

    Image image;
    D20Ball3D ball;
    Quaternion snapFrom, snapTo;
    float snapT = 1f;              // durunca öne dönen yüzün animasyonu (1 = bitti)
    const float SnapTime = 0.18f;
    const float SettleSpeed = 0.5f;   // zar bu hızın altına inince durmuş sayılır (son yavaş sürünme beklenmez)
    const float SettleTime = 0.05f;
    string pendingText;
    RectTransform diceRect;
    Rigidbody2D body;
    Vector2 origin = new Vector2(500f, 500f);
    Vector2 holdTarget;
    bool ready, holding, rolling;
    float rollTimer, stillTimer, flickerTimer;

    IEnumerator Start()
    {
        diceRect = (RectTransform)transform;
        image = GetComponent<Image>();
        image.sprite = null;
        image.color = Color.clear;   // görünmez ama tıklanabilir: zarın görüntüsü D20Ball3D
        BuildBall();
        SetLocked(Locked);

        yield return new WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();
        BuildPhysics();
        ready = true;
    }

    // Zarın görüntüsü: 3B futbol topu desenli D20, sayının arkasında
    void BuildBall()
    {
        var go = new GameObject("Ball3D", typeof(RectTransform), typeof(CanvasRenderer));
        var rt = (RectTransform)go.transform;
        rt.SetParent(transform, false);
        rt.SetAsFirstSibling();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        ball = go.AddComponent<D20Ball3D>();
        ball.raycastTarget = false;
        ball.SetOrientation(UnityEngine.Random.rotation);
        ball.SetOrientation(ball.FrontFaceTarget());

        // sayı: öndeki beyaz altıgenin içinde, siyah
        valueText.text = "";
        valueText.color = new Color(0.08f, 0.08f, 0.1f, 1f);
        valueText.fontStyle = FontStyle.Bold;
        valueText.fontSize = Mathf.RoundToInt(diceRect.rect.height * 0.2f);
        valueText.raycastTarget = false;
    }

    void BuildPhysics()
    {
        var world = new GameObject("DiceWorld2D");
        world.transform.position = origin;

        Vector2 size = area.rect.size / pixelsPerUnit;
        Vector2 half = size * 0.5f;
        float t = wallThickness;

        var mat = new PhysicsMaterial2D("DiceBounce") { bounciness = 0.8f, friction = 0.1f };

        CreateWall(world.transform, mat, "Wall_Top", new Vector2(0f, half.y + t * 0.5f), new Vector2(size.x + 2f * t, t));
        CreateWall(world.transform, mat, "Wall_Bottom", new Vector2(0f, -half.y - t * 0.5f), new Vector2(size.x + 2f * t, t));
        CreateWall(world.transform, mat, "Wall_Left", new Vector2(-half.x - t * 0.5f, 0f), new Vector2(t, size.y));
        CreateWall(world.transform, mat, "Wall_Right", new Vector2(half.x + t * 0.5f, 0f), new Vector2(t, size.y));

        var bodyGo = new GameObject("DiceBody");
        bodyGo.transform.SetParent(world.transform, false);
        bodyGo.transform.position = origin + diceRect.anchoredPosition / pixelsPerUnit;

        body = bodyGo.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.linearDamping = linearDamping;
        body.angularDamping = 0.8f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.sharedMaterial = mat;

        var col = bodyGo.AddComponent<CircleCollider2D>();
        col.radius = diceRect.rect.width * 0.5f / pixelsPerUnit;
        col.sharedMaterial = mat;
    }

    static void CreateWall(Transform parent, PhysicsMaterial2D mat, string name, Vector2 localPos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        var box = go.AddComponent<BoxCollider2D>();
        box.size = size;
        box.sharedMaterial = mat;
    }

    void FixedUpdate()
    {
        if (!ready || !holding) return;

        Vector2 targetWorld = origin + holdTarget / pixelsPerUnit;
        Vector2 v = (targetWorld - body.position) * followGain;
        body.linearVelocity = Vector2.ClampMagnitude(v, maxHoldSpeed);
        body.angularVelocity = 0f;
    }

    void Update()
    {
        if (!ready) return;
        if (Presenting) { SnapStep(); return; }

        diceRect.anchoredPosition = ((Vector2)body.position - origin) * pixelsPerUnit;
        diceRect.localRotation = Quaternion.identity;

        // 3B yuvarlanma: hız yönünde döner, fiziğin açısal hızı kadar da kendi ekseninde
        if (snapT < 1f) SnapStep();
        else if (body.linearVelocity.sqrMagnitude > 0.0001f || Mathf.Abs(body.angularVelocity) > 0.01f)
            ball.Roll(body.linearVelocity * pixelsPerUnit, body.angularVelocity * Time.deltaTime, Time.deltaTime);

        if (!rolling) return;

        rollTimer += Time.deltaTime;

        if (rollTimer > 0.3f && body.linearVelocity.magnitude < SettleSpeed) stillTimer += Time.deltaTime;
        else stillTimer = 0f;

        if (stillTimer > SettleTime || rollTimer > 12f) Settle();
    }

    public void SetLocked(bool locked)
    {
        Locked = locked;
        if (ball != null) ball.color = locked && !Presenting ? LockedColor : UnlockedColor;

        if (locked && holding) ReleaseHold(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!ready || rolling || Locked) return;

        holding = true;
        holdTarget = PointerLocal(eventData);
        body.linearDamping = 0f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (holding) holdTarget = PointerLocal(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (holding) ReleaseHold(true);
    }

    void ReleaseHold(bool allowThrow)
    {
        holding = false;
        body.linearDamping = linearDamping;

        Vector2 v = body.linearVelocity * throwBoost;
        if (!allowThrow || v.magnitude < minThrowSpeed)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }

        Launch(Vector2.ClampMagnitude(v, maxThrowSpeed));
    }

    Vector2 PointerLocal(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out Vector2 p);
        return p;
    }

    // Durunca en öndeki yüz tam öne döner; bitince sonuç yazılır
    void SnapStep()
    {
        if (snapT >= 1f) return;
        snapT = Mathf.Min(1f, snapT + Time.deltaTime / SnapTime);
        ball.SetOrientation(Quaternion.Slerp(snapFrom, snapTo, Mathf.SmoothStep(0f, 1f, snapT)));
        if (snapT >= 1f && pendingText != null) { valueText.text = pendingText; pendingText = null; }
    }

    // Sonuç gösterimi: zar ekranın ortasına kayıp büyür, okunaklı olsun diye gri tonu kalkar.
    public IEnumerator Present(float zoom, float duration)
    {
        Presenting = true;
        if (ball != null) ball.color = UnlockedColor;
        Vector2 from = diceRect.anchoredPosition;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            float k = t / duration;
            float e = 1f + 2.2f * Mathf.Pow(k - 1f, 3f) + 1.2f * Mathf.Pow(k - 1f, 2f);   // hafif taşıp oturur
            diceRect.anchoredPosition = Vector2.Lerp(from, Vector2.zero, Mathf.SmoothStep(0f, 1f, k));
            diceRect.localScale = Vector3.one * Mathf.LerpUnclamped(1f, zoom, e);
            yield return null;
        }
        diceRect.anchoredPosition = Vector2.zero;
        diceRect.localScale = Vector3.one * zoom;
        if (body != null) { body.position = origin; body.transform.position = origin; }
    }

    public void EndPresent()
    {
        Presenting = false;
        diceRect.localScale = Vector3.one;
        SetLocked(Locked);
    }

    // Zar atma sırası başlarken zarı ekranın ortasına, durgun halde getirir
    public void ResetToCenter()
    {
        if (!ready || rolling) return;
        holding = false;
        body.linearDamping = linearDamping;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.position = origin;
        body.SetRotation(0f);
        body.transform.position = origin;
        diceRect.anchoredPosition = Vector2.zero;
        diceRect.localRotation = Quaternion.identity;
        valueText.text = "";
    }

    public void AutoThrow()
    {
        if (!ready || rolling) return;
        Launch(UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(10f, 20f));
    }

    void Launch(Vector2 velocity)
    {
        rolling = true;
        rollTimer = stillTimer = flickerTimer = 0f;
        snapT = 1f;
        valueText.text = "";   // yuvarlanırken sayı görünmez

        body.linearVelocity = velocity;
        body.angularVelocity = 0f;
        float speedFactor = Mathf.Clamp(velocity.magnitude / 10f, 0.6f, 1.5f);
        body.AddTorque(UnityEngine.Random.Range(0.6f, 1f) * torqueImpulse * speedFactor * (UnityEngine.Random.value < 0.5f ? -1f : 1f), ForceMode2D.Impulse);

        OnThrown?.Invoke();
    }

    void Settle()
    {
        rolling = false;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.SetRotation(0f);

        int result = UnityEngine.Random.Range(1, 21);
        pendingText = result.ToString();   // yüz öne dönünce yazılır
        snapFrom = ball.orientation;
        snapTo = ball.FrontFaceTarget();
        snapT = 0f;

        manager.RollDiceAndExecute(result);
        OnResolved?.Invoke();
    }
}

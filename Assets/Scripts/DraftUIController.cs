using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Hamle akışı:
//  1) Yerleştir: sırası gelen tarafın slotları ekrana ortalı bir overlay olarak açılır, kartlar dizilir.
//  2) Zar: onaydan sonra kartlar küçülüp el konumuna düz sıra olarak iner, zar ortada belirir; ekranın her yerinden atılır.
//  3) Sonuç: zar durunca kartlar ortaya gelir, gelen kart yükselir, diğerleri kararır; mesajdan sonra yeni el dağıtılır.
[RequireComponent(typeof(MatchTurnManager))]
public class DraftUIController : MonoBehaviour
{
    public SlotUI[] slotUIs = new SlotUI[5];
    public CardDragDrop[] handCards = new CardDragDrop[5];
    public OpponentCardUI[] opponentCards = new OpponentCardUI[5];
    public ThrowableDice2D dice;
    public Text possessionText;
    public Text resultText;
    public Text warningText;
    public RectTransform deckPile;      // kart dağıtma efektinin başladığı nokta
    public HalfTimeFlow halfTime;       // devre arası: soyunma odası
    public SlotRowAnimator slotRow;     // slotların bulunduğu overlay ve hareketi
    public Text overlayTitle;
    public Button randomButton;
    public Button confirmButton;        // kartlar dizilince zara geçmek için onay
    public CanvasGroup diceGroup;       // zarın görünürlüğü
    public CanvasGroup throwZone;       // tam ekran fırlatma alanı
    public CanvasGroup statusBanner;    // ekranın ortasına animasyonla gelen durum mesajı

    enum Phase { Placing, Rolling, Result }

    MatchTurnManager manager;
    Button bannerClose;   // durum mesajının sağ üst köşesindeki X
    bool bannerClosed;
    bool matchOver;
    List<CardData> deck;
    Coroutine flowRoutine;
    readonly bool[] opponentLocked = new bool[5];   // rakibin elinde morali yetmeyen kartlar
    int rolledSlot = -1;   // zarın geldiği slot
    bool rolledSuccess;
    Phase phase = Phase.Placing;
    string message = "";

    // Tempo (saniye)
    const float ResultPause = 0.8f;     // gelen kart belli olduktan sonra, mesajdan önce
    const float DiceSnapWait = 0.18f;   // zar durunca yüzün öne dönmesi
    const float DiceZoom = 2.4f;        // sonuç gösteriminde zar bu kadar büyür
    const float DiceZoomTime = 0.2f;
    const float DiceResultHold = 0.7f;  // büyütülmüş zar ekranda kalma süresi
    const float DiceFadeTime = 0.12f;
    const float BannerHold = 1.7f;      // durum mesajı ekranda kalma süresi (golde daha uzun)
    const float FilledPause = 0.1f;     // ONAYLA'dan sonra, kartlar inmeden önce
    const float AIThinkTime = 1.4f;     // rakip kartlarına bakar
    const float AICardFly = 0.45f;      // rakip kartı elden slota uçar
    const float AICardGap = 0.8f;       // iki kart arası
    const float AIBeforeThrow = 1.0f;   // zar belirdikten sonra rakip atmadan önce

    void Start()
    {
        manager = GetComponent<MatchTurnManager>();
        if (!ResolveReferences())
        {
            Debug.LogError("DraftUIController: UI eksik. Tools > Setup Full Game Scene menüsünü tekrar çalıştırın.", this);
            enabled = false;
            return;
        }
        deck = CardLibrary.CreateDeck();
        CardDragDrop.PlayableCheck = c => ZoneRules.Fits(c, manager.State);   // elde uyumsuz kartları gri göster
        CardDragDrop.LockCheck = manager.IsLocked;

        manager.OnDiceRolled += HandleDiceRolled;
        manager.OnPossessionChanged += p => message += p == Possession.Opponent ? "\nTop rakibe geçti!" : "\nTop sana geçti!";
        manager.OnGoalScored += () => message += "<color=#FFD84D>GOOOL!</color>";
        manager.OnShotResolved += o => message += ShotText(o);
        manager.OnMatchEvent += t => message += "\n" + t;

        // sonuç yazısı birkaç satır olabilir: sığmazsa küçülsün
        resultText.resizeTextForBestFit = true;
        resultText.resizeTextMinSize = 18;
        resultText.resizeTextMaxSize = 46;
        resultText.supportRichText = true;
        resultText.text = "";

        // Sıralama katmanları: zar her zaman en üstte (kartların, mesajın ve overlay'in üstünde), mesaj onun altında
        EnsureLayer(dice.gameObject, 50, true);
        if (statusBanner != null)
        {
            EnsureLayer(statusBanner.gameObject, 45, true);   // X butonu tıklansın diye raycaster gerekir
            bannerClose = EnsureBannerClose();
            bannerClose.onClick.AddListener(() => bannerClosed = true);
            bannerClose.gameObject.SetActive(false);
        }

        dice.OnThrown += HandleThrown;
        dice.OnResolved += HandleResolved;

        randomButton.onClick.AddListener(RandomPlace);
        if (confirmButton == null) confirmButton = CreateConfirmButton();
        confirmButton.onClick.AddListener(ConfirmPlacement);
        SetDiceVisible(false);

        manager.deck = deck;
        manager.StartTurn();
        DealHand();
        UpdateTexts();
    }

    bool ResolveReferences()
    {
        if (dice == null) dice = FindAnyObjectByType<ThrowableDice2D>(FindObjectsInactive.Include);

        var slots = FindObjectsByType<SlotUI>(FindObjectsInactive.Include);
        if (slotUIs == null || slotUIs.Length != 5) slotUIs = new SlotUI[5];
        foreach (var s in slots)
            if (s.slotIndex >= 0 && s.slotIndex < 5 && slotUIs[s.slotIndex] == null) slotUIs[s.slotIndex] = s;

        var cards = FindObjectsByType<CardDragDrop>(FindObjectsInactive.Include);
        System.Array.Sort(cards, (a, b) => string.CompareOrdinal(a.name, b.name));
        if (handCards == null || handCards.Length != 5) handCards = new CardDragDrop[5];
        for (int i = 0; i < 5 && i < cards.Length; i++)
            if (handCards[i] == null) handCards[i] = cards[i];

        var opp = FindObjectsByType<OpponentCardUI>(FindObjectsInactive.Include);
        System.Array.Sort(opp, (a, b) => string.CompareOrdinal(a.name, b.name));
        if (opponentCards == null || opponentCards.Length != 5) opponentCards = new OpponentCardUI[5];
        for (int i = 0; i < 5 && i < opp.Length; i++)
            if (opponentCards[i] == null) opponentCards[i] = opp[i];

        if (possessionText == null) possessionText = FindText("PossessionText");
        if (resultText == null) resultText = FindText("ResultText");
        if (warningText == null) warningText = FindText("WarningText");
        if (overlayTitle == null) overlayTitle = FindText("OverlayTitle");
        if (slotRow == null) slotRow = FindAnyObjectByType<SlotRowAnimator>();
        if (randomButton == null) { var go = GameObject.Find("RandomPlaceButton"); if (go != null) randomButton = go.GetComponent<Button>(); }
        if (confirmButton == null) { var go = GameObject.Find("ConfirmButton"); if (go != null) confirmButton = go.GetComponent<Button>(); }
        if (diceGroup == null && dice != null) diceGroup = dice.GetComponent<CanvasGroup>();
        if (throwZone == null) { var go = GameObject.Find("ThrowZone"); if (go != null) throwZone = go.GetComponent<CanvasGroup>(); }
        if (statusBanner == null) { var go = GameObject.Find("StatusBanner"); if (go != null) statusBanner = go.GetComponent<CanvasGroup>(); }

        if (dice != null && dice.manager == null) dice.manager = manager;
        foreach (var s in slotUIs)
            if (s != null && s.manager == null) s.manager = manager;

        if (dice == null || possessionText == null || resultText == null) return false;
        if (slotRow == null || halfTime == null || randomButton == null || diceGroup == null || throwZone == null) return false;
        foreach (var s in slotUIs) if (s == null) return false;
        foreach (var c in handCards) if (c == null) return false;
        foreach (var o in opponentCards) if (o == null) return false;
        return true;
    }

    static void EnsureLayer(GameObject go, int order, bool raycast)
    {
        var c = go.GetComponent<Canvas>();
        if (c == null) c = go.AddComponent<Canvas>();
        c.overrideSorting = true;
        c.sortingOrder = order;
        if (raycast && go.GetComponent<GraphicRaycaster>() == null) go.AddComponent<GraphicRaycaster>();
    }

    static Text FindText(string objectName)
    {
        var go = GameObject.Find(objectName);
        return go != null ? go.GetComponent<Text>() : null;
    }

    void Update()
    {
        bool playerTurn = manager.CurrentPossession == Possession.Player;
        bool filled = manager.AllPlayablePlaced;

        bool canThrow = phase == Phase.Rolling && playerTurn;
        dice.SetLocked(!canThrow);
        throwZone.blocksRaycasts = canThrow && !dice.IsRolling;

        // Slotlar dolunca zara otomatik geçilmez: oyuncu ONAYLA'ya basana kadar dizilimi değiştirebilir
        bool canConfirm = phase == Phase.Placing && playerTurn && filled && flowRoutine == null && !CardDragDrop.DragLocked;

        if (warningText != null)
        {
            string w;
            if (!playerTurn) w = "Rakip oynuyor...";
            else if (canConfirm) w = "Dizilim hazır, ONAYLA'ya bas";
            else if (phase == Phase.Placing) w = "Kartlarını slotlara yerleştir";
            else if (phase == Phase.Rolling) w = dice.IsRolling ? "" : "ZARI AT!\nZarı tut, sürükleyip bırak";
            else w = "";
            warningText.text = w;
        }

        if (overlayTitle != null)
            overlayTitle.text = phase == Phase.Result ? "SONUÇ"
                : playerTurn ? "KARTLARINI YERLEŞTİR" : "RAKİP KARTLARINI DİZİYOR";

        bool canPlace = false;
        if (phase == Phase.Placing && playerTurn && !CardDragDrop.DragLocked && !filled)
            foreach (var c in handCards)
                if (c.Data != null && c.CurrentSlot == null && !c.Locked) { canPlace = true; break; }
        randomButton.interactable = canPlace;
        randomButton.gameObject.SetActive(phase == Phase.Placing && playerTurn && flowRoutine == null && !canConfirm);
        confirmButton.gameObject.SetActive(canConfirm);
    }

    // "ONAYLA": dizilim kesinleşir, kartlar el konumuna iner, zar belirir.
    void ConfirmPlacement()
    {
        if (phase != Phase.Placing || manager.CurrentPossession != Possession.Player) return;
        if (!manager.AllPlayablePlaced || flowRoutine != null || CardDragDrop.DragLocked) return;
        flowRoutine = StartCoroutine(ToRolling(false));
    }

    // Durum mesajının X butonu: builder kurduysa onu kullanır, yoksa çalışma anında üretir.
    Button EnsureBannerClose()
    {
        var existing = statusBanner.transform.Find("BannerClose");
        if (existing != null && existing.GetComponent<Button>() != null) return existing.GetComponent<Button>();

        var go = new GameObject("BannerClose", typeof(RectTransform), typeof(Image), typeof(Button));
        var rt = (RectTransform)go.transform;
        rt.SetParent(statusBanner.transform, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.sizeDelta = new Vector2(56f, 56f);
        rt.anchoredPosition = new Vector2(-10f, -10f);
        var img = go.GetComponent<Image>();
        img.color = new Color(0.85f, 0.25f, 0.2f, 1f);
        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;

        var txtGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
        var trt = (RectTransform)txtGo.transform;
        trt.SetParent(rt, false);
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;
        var txt = txtGo.GetComponent<Text>();
        txt.font = resultText.font;
        txt.text = "X";
        txt.fontSize = 34;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.raycastTarget = false;
        return btn;
    }

    // Sahne eski builder ile kurulduysa: RASTGELE DİZ butonunun kopyasından ONAYLA butonu üret.
    Button CreateConfirmButton()
    {
        var go = Instantiate(randomButton.gameObject, randomButton.transform.parent);
        go.name = "ConfirmButton";
        var img = go.GetComponent<Image>();
        if (img != null) img.color = new Color(0.3f, 0.85f, 0.4f, 1f);
        var txt = go.GetComponentInChildren<Text>();
        if (txt != null) txt.text = "ONAYLA";
        var btn = go.GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        go.SetActive(false);
        return btn;
    }

    // "RASTGELE DİZ": elde kalan kartları boş slotlara rastgele yerleştirir.
    void RandomPlace()
    {
        if (phase != Phase.Placing || manager.CurrentPossession != Possession.Player || CardDragDrop.DragLocked) return;

        var empty = new List<SlotUI>();
        foreach (var s in slotUIs) if (s.Occupant == null) empty.Add(s);
        var cards = new List<CardDragDrop>();
        foreach (var c in handCards) if (c.Data != null && c.CurrentSlot == null && !c.Locked) cards.Add(c);

        for (int i = empty.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (empty[i], empty[j]) = (empty[j], empty[i]);
        }
        for (int i = 0; i < cards.Count && i < empty.Count; i++)
            empty[i].PlaceCard(cards[i]);
    }

    // ----- Overlay ve zar -----

    void SetDiceVisible(bool visible)
    {
        diceGroup.alpha = visible ? 1f : 0f;
        diceGroup.blocksRaycasts = visible;
        dice.transform.localScale = Vector3.one;
    }

    IEnumerator PopDice()
    {
        dice.ResetToCenter();
        SetDiceVisible(true);
        const float d = 0.15f;
        for (float t = 0f; t < d; t += Time.unscaledDeltaTime)
        {
            float k = t / d;
            float s = 1f + 0.25f * Mathf.Sin(k * Mathf.PI) ;   // hafif büyüyüp oturur
            dice.transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 1f, k) * s / (1f + 0.25f * Mathf.Sin(Mathf.PI));
            yield return null;
        }
        dice.transform.localScale = Vector3.one;
    }

    // Slot sırası elin yerine iner: morali yetmeyen kartlar altında kalmasın
    void HideLockedCards()
    {
        if (manager.CurrentPossession == Possession.Player)
        {
            foreach (var c in handCards) if (c.Locked) c.Hide();
        }
        else
            for (int i = 0; i < opponentCards.Length; i++) if (opponentLocked[i]) opponentCards[i].Hide();
    }

    // Kartlar dizildi: sıra sahibinin el konumuna iner, zar belirir. auto = rakip zarı kendisi atar.
    IEnumerator ToRolling(bool auto)
    {
        CardDragDrop.DragLocked = true;
        yield return new WaitForSeconds(FilledPause);
        HideLockedCards();
        yield return slotRow.ToHand(manager.CurrentPossession);
        phase = Phase.Rolling;
        yield return PopDice();
        if (auto)
        {
            yield return new WaitForSeconds(AIBeforeThrow);
            dice.AutoThrow();
        }
        flowRoutine = null;
    }

    void HandleThrown()
    {
        CardDragDrop.DragLocked = true;
        foreach (var s in slotUIs) s.ClearHighlight();
        message = "";
    }

    // Durum mesajı: ekranın ortasına büyüyerek gelir, bekler, yukarı kayarak solar.
    IEnumerator ShowBanner(string text, float hold)
    {
        if (statusBanner == null || string.IsNullOrEmpty(text)) yield break;
        resultText.text = text;
        var rt = (RectTransform)statusBanner.transform;

        const float inT = 0.3f, outT = 0.35f;
        for (float t = 0f; t < inT; t += Time.unscaledDeltaTime)
        {
            float k = t / inT;
            rt.localScale = Vector3.one * Mathf.LerpUnclamped(0.5f, 1f, EaseOutBack(k));
            rt.anchoredPosition = new Vector2(0f, Mathf.Lerp(-40f, 0f, k));
            statusBanner.alpha = Mathf.Clamp01(k * 1.5f);
            yield return null;
        }
        rt.localScale = Vector3.one;
        rt.anchoredPosition = Vector2.zero;
        statusBanner.alpha = 1f;

        // Mesaj otomatik geçmez: oyuncu sağ üstteki X ile kapatır
        if (bannerClose != null)
        {
            bannerClosed = false;
            statusBanner.blocksRaycasts = true;
            statusBanner.interactable = true;
            bannerClose.gameObject.SetActive(true);
            manager.ClockRunning = false;   // mesaj okunurken maç saati durur
            while (!bannerClosed) yield return null;
            manager.ClockRunning = !manager.TimeUp && !matchOver;
            bannerClose.gameObject.SetActive(false);
            statusBanner.blocksRaycasts = false;
            statusBanner.interactable = false;
        }
        else yield return new WaitForSeconds(hold);

        for (float t = 0f; t < outT; t += Time.unscaledDeltaTime)
        {
            float k = t / outT;
            rt.localScale = Vector3.one * Mathf.Lerp(1f, 1.06f, k);
            rt.anchoredPosition = new Vector2(0f, Mathf.Lerp(0f, 40f, k));
            statusBanner.alpha = 1f - k;
            yield return null;
        }
        statusBanner.alpha = 0f;
        rt.localScale = Vector3.one;
        rt.anchoredPosition = Vector2.zero;
    }

    static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float p = x - 1f;
        return 1f + c3 * p * p * p + c1 * p * p;
    }

    void HandleDiceRolled(int roll, int slotIndex, bool success)
    {
        rolledSlot = slotIndex;   // vurgu, kartlar ortaya gelince yapılır (AfterRoll)
        rolledSuccess = success;

        string who = manager.CurrentPossession == Possession.Player ? "Sen" : "Rakip";
        var card = slotIndex >= 0 ? manager.slots[slotIndex].currentCard : null;
        message = $"{who} - Zar: {roll}\nSlot {slotIndex}: {(card != null ? card.cardName : "BOŞ")}\n";
        if (card != null && card.isNegative) message += $"<color=#ff6a5a>OLUMSUZ KART!</color> {NegativeText(card.negativeEffect)}";
        else if (success) message += card.IsShot ? "ŞUT... " : "<color=#7CFC8A>BAŞARILI!</color> Atak ilerliyor.";
        else message += card != null ? "<color=#ff6a5a>BAŞARISIZ!</color> Kart bu duruma uymuyor." : "<color=#ff6a5a>BAŞARISIZ!</color> Slot boş.";
    }

    static string ShotText(ShotOutcome o)
    {
        switch (o)
        {
            case ShotOutcome.Save: return "KALECİ KURTARDI!";
            case ShotOutcome.Corner: return "Savunmaya çarptı, KORNER!";
            case ShotOutcome.Post: return "DİREKTEN DÖNDÜ!";
            case ShotOutcome.Wide: return "Top auta gitti.";
            default: return "";   // gol mesajı OnGoalScored'dan
        }
    }

    static string NegativeText(NegativeEffect e)
    {
        switch (e)
        {
            case NegativeEffect.CounterAttack: return "Kontra atak: karşı taraf topu kaptığı yerden hızla çıkıyor.";
            case NegativeEffect.Reset: return "Oyun durdu, atak baştan kuruluyor.";
            default: return "Atak durdu, karşı tarafa serbest vuruş.";
        }
    }

    void HandleResolved()
    {
        UpdateTexts();
        if (flowRoutine != null) StopCoroutine(flowRoutine);
        flowRoutine = StartCoroutine(AfterRoll());
    }

    // Zar durdu: ekranın ortasına kayıp büyür, kısa süre okunur, sonra solar.
    IEnumerator ShowDiceResult()
    {
        yield return new WaitForSeconds(DiceSnapWait);
        yield return dice.Present(DiceZoom, DiceZoomTime);
        yield return new WaitForSeconds(DiceResultHold);
        for (float t = 0f; t < DiceFadeTime; t += Time.unscaledDeltaTime)
        {
            diceGroup.alpha = 1f - t / DiceFadeTime;
            yield return null;
        }
        SetDiceVisible(false);
        dice.EndPresent();
    }

    IEnumerator AfterRoll()
    {
        phase = Phase.Result;
        CardDragDrop.DragLocked = true;
        yield return ShowDiceResult();
        yield return slotRow.ToCenter();
        if (rolledSlot >= 0)
        {
            slotUIs[rolledSlot].SetHighlight(rolledSuccess);
            yield return slotRow.Reveal(rolledSlot);
        }
        yield return new WaitForSeconds(ResultPause);
        yield return ShowBanner(message, message.Contains("GOOOL") ? BannerHold + 0.8f : BannerHold);

        if (manager.TimeUp) { yield return EndMatch(); yield break; }   // süre doldu: son hamle oynandı, maç biter
        if (manager.HalfTimePending) yield return HalfTime();   // 45:00: oynanan hamle bitti, devre arası

        DealHand();
        phase = Phase.Placing;
        if (manager.CurrentPossession == Possession.Opponent) yield return OpponentTurn();
        flowRoutine = null;
    }

    // Devre arası: skor mesajı, X ile kapatılınca soyunma odası açılır; oradan çıkınca ikinci yarı rakibin santrasıyla başlar.
    IEnumerator HalfTime()
    {
        int a = manager.ScorePlayer, b = manager.ScoreOpponent;
        yield return ShowBanner($"<color=#FFD84D>İLK YARI SONA ERDİ</color>\nSEN {a} - {b} RAKİP\n<size=24>İkinci yarıyı rakip santrayla başlatır</size>", BannerHold * 2f);
        yield return halfTime.Run();
        manager.StartSecondHalf();
        manager.ClockRunning = true;
    }

    // Maç sonu: skor ve sonuç mesajı; X ile kapatılınca yeni maç başlar.
    IEnumerator EndMatch()
    {
        matchOver = true;
        manager.ClockRunning = false;
        phase = Phase.Result;
        CardDragDrop.DragLocked = true;
        foreach (var c in handCards) c.ShowBack();
        yield return slotRow.FadeOut();

        int a = manager.ScorePlayer, b = manager.ScoreOpponent;
        string res = a > b ? "<color=#7CFC8A>KAZANDIN!</color>" : a < b ? "<color=#ff6a5a>KAYBETTİN</color>" : "<color=#FFD84D>BERABERE</color>";
        yield return ShowBanner($"<color=#FFD84D>MAÇ BİTTİ</color>\nSEN {a} - {b} RAKİP\n{res}\n<size=22>Kapatınca yeni maç başlar</size>", BannerHold * 2f);
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    IEnumerator OpponentTurn()
    {
        yield return new WaitForSeconds(AIThinkTime);

        var hand = new List<CardData>(manager.hand);
        var free = new List<int>();
        for (int i = 0; i < slotUIs.Length; i++) free.Add(i);

        // Rakip kartlarını mantıklı dizer: duruma uyan kartları zarın en çok geldiği slotlara
        // (5-9 beş sayı), olumsuz ve uyumsuz kartları en az geldiği slotlara (18-20, sonra 1-4) koyar.
        int[] bestSlots = { 1, 2, 3, 0, 4 };
        int[] worstSlots = { 4, 0, 3, 2, 1 };
        var plan = new List<(int idx, CardData card, int slot)>();
        var state = manager.State;
        for (int i = 0; i < hand.Count; i++)
        {
            var c = hand[i];
            if (manager.IsLocked(c)) continue;   // moral yetmiyor: elde kalır
            bool good = ZoneRules.Fits(c, state);
            foreach (int s in good ? bestSlots : worstSlots)
                if (free.Contains(s)) { free.Remove(s); plan.Add((i, c, s)); break; }
        }
        plan.Sort((a, b) => a.slot.CompareTo(b.slot));

        // Kartlar tek tek, rakibin elinden slota uçarak yerleşir
        foreach (var (idx, c, slot) in plan)
        {
            if (manager.PlaceCard(c, slot))
            {
                slotUIs[slot].SetAICard(c);
                if (idx < opponentCards.Length) opponentCards[idx].FlyTo(slotUIs[slot], AICardFly);
            }
            yield return new WaitForSeconds(AICardGap);
        }

        yield return ToRolling(true);
    }

    Transform DeckTransform()
    {
        if (deckPile == null)
        {
            var go = GameObject.Find("DealSource");
            if (go != null) deckPile = (RectTransform)go.transform;
        }
        return deckPile;
    }

    void DealHand()
    {
        var dealt = new List<CardData>(manager.hand);
        bool playerTurn = manager.CurrentPossession == Possession.Player;

        foreach (var s in slotUIs) { s.ClearOccupant(); s.ClearHighlight(); }
        slotRow.ClearReveal();

        for (int i = 0; i < handCards.Length; i++)
        {
            handCards[i].ResetToHome();
            if (playerTurn) handCards[i].Deal(i < dealt.Count ? dealt[i] : null, DeckTransform(), 0.4f + i * 0.15f);
            else handCards[i].ShowBack();

            opponentCards[i].ResetToHome();
            opponentLocked[i] = !playerTurn && i < dealt.Count && manager.IsLocked(dealt[i]);
            if (playerTurn) opponentCards[i].ShowBack();
            else opponentCards[i].ShowFace(i < dealt.Count ? dealt[i] : null);
            if (opponentLocked[i]) opponentCards[i].view.SetLocked();
        }

        CardDragDrop.DragLocked = !playerTurn;
        UpdateTexts();
    }

    void UpdateTexts()
    {
        bool playerTurn = manager.CurrentPossession == Possession.Player;
        possessionText.text = playerTurn ? "SIRA SENDE" : "SIRA RAKİPTE";
        possessionText.color = playerTurn ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.45f, 0.4f);
    }
}

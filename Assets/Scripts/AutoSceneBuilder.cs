#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class AutoSceneBuilder
{
    static Font font;
    const string UIArtPath = "Assets/Art/UIArt.asset";
    const string CardArtPath = "Assets/Art/CardArtSet.asset";
    static CardArtSet cardArt;
    static Sprite dotSprite;   // moral noktaları ve kart bedeli rozeti

    [MenuItem("Tools/Setup Full Game Scene")]
    public static void SetupFullGameScene()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var art = AssetDatabase.LoadAssetAtPath<UIArt>(UIArtPath);
        if (art == null) { Debug.LogError($"UIArt bulunamadı: {UIArtPath}"); return; }
        dotSprite = art.playerDot;
        cardArt = AssetDatabase.LoadAssetAtPath<CardArtSet>(CardArtPath);
        if (cardArt == null) { Debug.LogError($"CardArtSet bulunamadı: {CardArtPath}"); return; }

        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
        }

        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        var oldUi = canvas.transform.Find("DraftUI");
        if (oldUi != null) Object.DestroyImmediate(oldUi.gameObject);
        var oldPreMatch = canvas.transform.Find("PreMatchUI");
        if (oldPreMatch != null) Object.DestroyImmediate(oldPreMatch.gameObject);
        var oldRoot = GameObject.Find("GameRoot");
        if (oldRoot != null) Object.DestroyImmediate(oldRoot);
        var oldDeck = GameObject.Find("DeckUI");
        if (oldDeck != null) Object.DestroyImmediate(oldDeck);

        var root = Panel(canvas.transform, "DraftUI", Vector2.zero, Vector2.one, new Color(0.05f, 0.35f, 0.12f, 1f));

        var gameRoot = new GameObject("GameRoot", typeof(MatchTurnManager), typeof(DraftUIController));
        var manager = gameRoot.GetComponent<MatchTurnManager>();
        var ctrl = gameRoot.GetComponent<DraftUIController>();


        // Tüm satırlar aynı 5 sütun merkezine hizalı: sütun i merkezi = centerX + (i-2)*step
        const float centerX = 0.5f;
        const float cardW = 0.065f, cardH = 0.165f;
        var panelDark = new Color(0.2f, 0.2f, 0.2f, 0.9f);

        // ---- Düzen: ortada geniş mini saha, üstte rakibin eli, altta oyuncunun eli, sağda olay yazıları ----
        // Stadyum: tribün, çim kenar ve reklam panoları (her şeyin arkasında)
        Vector2 pitchMin = new Vector2(0.16f, 0.215f), pitchMax = new Vector2(0.84f, 0.775f);   // üstünde skor tabelası
        var stadiumRt = Panel(root, "Stadium", Vector2.zero, Vector2.one, Color.clear);
        stadiumRt.GetComponent<Image>().raycastTarget = false;
        var stadium = stadiumRt.gameObject.AddComponent<StadiumView>();
        stadium.pitchMin = pitchMin;
        stadium.pitchMax = pitchMax;
        stadium.Build();

        // Mini saha (maç takibi): ekrana ortalı ve geniş
        var trackerRt = Panel(root, "MatchTracker", pitchMin, pitchMax, Color.clear);
        trackerRt.GetComponent<Image>().raycastTarget = false;
        var tracker = trackerRt.gameObject.AddComponent<MatchTracker>();
        tracker.showScore = false;   // skor ve süre sahanın üstündeki tabelada (ScoreBoardUI)
        tracker.Build();

        ctrl.possessionText = Label(root, "PossessionText", "SIRA", 40, new Vector2(0.015f, 0.925f), new Vector2(0.3f, 0.995f), TextAnchor.MiddleLeft);
        ctrl.possessionText.fontStyle = FontStyle.Bold;
        var posOutline = ctrl.possessionText.gameObject.AddComponent<Outline>();
        posOutline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        posOutline.effectDistance = new Vector2(2.5f, -2.5f);

        // Sağ sütun: yönlendirme (kart yerleştir / zarı at)
        var warn = Label(root, "WarningText", "", 26, new Vector2(0.885f, 0.40f), new Vector2(0.995f, 0.60f), TextAnchor.MiddleCenter);
        warn.color = new Color(1f, 0.8f, 0.3f, 1f);
        warn.fontStyle = FontStyle.Bold;
        var warnOutline = warn.gameObject.AddComponent<Outline>();
        warnOutline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        warnOutline.effectDistance = new Vector2(2.5f, -2.5f);
        ctrl.warningText = warn;

        // Rakibin eli: oyuncunun eli gibi hafif binen yelpaze, üstte aynalanmış (kenarlar yukarı kalkık), sahanın üstünde
        const float oppW = 0.045f, oppH = 0.115f, oppStep = 0.04f;
        for (int i = 0; i < 5; i++)
        {
            float t = i - 2;
            float x0 = centerX + t * oppStep - oppW * 0.5f;
            float yOff = t * t * 0.006f;
            var oc = Panel(root, $"Opp_{i}", new Vector2(x0, 0.85f + yOff), new Vector2(x0 + oppW, 0.85f + oppH + yOff), Color.white);
            oc.localRotation = Quaternion.Euler(0f, 0f, t * 5f);
            var ui = oc.gameObject.AddComponent<OpponentCardUI>();
            ui.view = BuildCardFace(oc, 0.5f);
            ctrl.opponentCards[i] = ui;
        }

        // Hamle overlay'i: sırası gelen tarafın slotları ekrana ortalı açılır, onaydan sonra el konumuna iner (SlotRowAnimator)
        const float ovMinX = 0.12f, ovMaxX = 0.88f, ovMinY = 0.215f, ovMaxY = 0.775f;   // üstte skor tabelası görünür kalır
        var overlayRt = Panel(root, "SlotOverlay", new Vector2(ovMinX, ovMinY), new Vector2(ovMaxX, ovMaxY), new Color(0.03f, 0.07f, 0.05f, 0.85f));
        overlayRt.gameObject.AddComponent<CanvasGroup>();
        ctrl.slotRow = overlayRt.gameObject.AddComponent<SlotRowAnimator>();
        ctrl.overlayTitle = Label(overlayRt, "OverlayTitle", "KARTLARINI YERLEŞTİR", 40, new Vector2(0f, 0.87f), new Vector2(1f, 0.99f), TextAnchor.MiddleCenter);
        ctrl.overlayTitle.fontStyle = FontStyle.Bold;
        ctrl.slotRow.slots = ctrl.slotUIs;
        ctrl.slotRow.backdrop = overlayRt.GetComponent<Image>();
        ctrl.slotRow.title = ctrl.overlayTitle;

        string[] ranges = { "0-4", "5-9", "10-13", "14-17", "18-20" };
        // Slotlar kart oranında (en/boy = kart): kart slota boşluksuz oturur. Aralık rozeti slotun üstünde.
        const float bigColW = 0.125f, bigStep = 0.145f;
        const float cardAspect = (cardW * 1920f) / (cardH * 1080f);
        const float slotH = bigColW * 1920f / cardAspect / 1080f;
        const float slotMinY = 0.312f, slotMaxY = slotMinY + slotH;
        for (int i = 0; i < 5; i++)
        {
            float cx = centerX + (i - 2) * bigStep;
            float x0 = (cx - bigColW * 0.5f - ovMinX) / (ovMaxX - ovMinX);
            float x1 = (cx + bigColW * 0.5f - ovMinX) / (ovMaxX - ovMinX);
            float y0 = (slotMinY - ovMinY) / (ovMaxY - ovMinY);
            float y1 = (slotMaxY - ovMinY) / (ovMaxY - ovMinY);
            var box = Panel(overlayRt, $"Slot_{i}", new Vector2(x0, y0), new Vector2(x1, y1), panelDark);
            var slot = box.gameObject.AddComponent<SlotUI>();
            slot.slotIndex = i;
            slot.manager = manager;
            slot.background = box.GetComponent<Image>();
            slot.background.color = new Color(0.03f, 0.09f, 0.06f, 0.75f);
            SetSprite(slot.background, art.slotFill);
            slot.art = art;
            slot.frame = Panel(box, "Frame", Vector2.zero, Vector2.one, Color.white).GetComponent<Image>();
            slot.frame.raycastTarget = false;
            // Boş slotta ortada soluk zar aralığı ve "KART BIRAK" yazısı
            slot.hint = Label(box, "Hint", $"{ranges[i]}\n<size=20>KART BIRAK</size>", 54, new Vector2(0.05f, 0.25f), new Vector2(0.95f, 0.75f), TextAnchor.MiddleCenter);
            slot.hint.supportRichText = true;
            slot.hint.fontStyle = FontStyle.Bold;
            slot.hint.color = new Color(1f, 1f, 1f, 0.22f);
            slot.aiText = Label(box, "AIText", "", 20, new Vector2(0.05f, 0.1f), new Vector2(0.95f, 0.85f), TextAnchor.MiddleCenter);
            slot.aiText.supportRichText = true;
            slot.shade = Part(box, "Shade", Vector2.zero, Vector2.one, Color.clear).GetComponent<Image>();
            SetSprite(slot.shade, art.slotFill);
            // Zar aralığı rozeti: slotun hemen üstünde
            var badge = Panel(box, "Badge", new Vector2(0.22f, 1.025f), new Vector2(0.78f, 1.155f), new Color(0.08f, 0.1f, 0.14f, 0.95f));
            badge.GetComponent<Image>().raycastTarget = false;
            SetSprite(badge.GetComponent<Image>(), art.slotBadge);
            slot.label = Label(badge, "Text", $"ZAR {ranges[i]}", 26, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
            slot.label.fontStyle = FontStyle.Bold;
            slot.label.color = new Color(1f, 0.85f, 0.35f, 1f);
            slot.labelFraction = 0.018f;   // kart slotu neredeyse tam doldurur (birkaç piksel çerçeve kalır)
            ctrl.slotUIs[i] = slot;
        }

        var rb = Panel(overlayRt, "RandomPlaceButton", new Vector2(0.4f, 0.02f), new Vector2(0.6f, 0.115f), new Color(0.95f, 0.75f, 0.2f, 1f));
        var randomBtn = rb.gameObject.AddComponent<Button>();
        randomBtn.targetGraphic = rb.GetComponent<Image>();
        var rbColors = randomBtn.colors;
        rbColors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
        randomBtn.colors = rbColors;
        var rbText = Label(rb, "Text", "RASTGELE DİZ", 26, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        rbText.color = new Color(0.12f, 0.1f, 0.05f, 1f);
        rbText.fontStyle = FontStyle.Bold;
        ctrl.randomButton = randomBtn;

        // ONAYLA: slotlar dolunca RASTGELE DİZ'in yerinde görünür, basılınca zara geçilir
        var cb = Panel(overlayRt, "ConfirmButton", new Vector2(0.4f, 0.02f), new Vector2(0.6f, 0.115f), new Color(0.3f, 0.85f, 0.4f, 1f));
        var confirmBtn = cb.gameObject.AddComponent<Button>();
        confirmBtn.targetGraphic = cb.GetComponent<Image>();
        var cbText = Label(cb, "Text", "ONAYLA", 26, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        cbText.color = new Color(0.05f, 0.15f, 0.07f, 1f);
        cbText.fontStyle = FontStyle.Bold;
        ctrl.confirmButton = confirmBtn;

        // Skor tabelası: sahanın üstünde ortalı; ev sahibi | skor - süre - skor | rakip. Overlay'in üstünde kalır.
        var boardRt = Panel(root, "ScoreBoard", new Vector2(0.27f, 0.782f), new Vector2(0.73f, 0.845f), Color.clear);
        boardRt.GetComponent<Image>().raycastTarget = false;
        var board = boardRt.gameObject.AddComponent<ScoreBoardUI>();
        board.art = art;
        board.Build();

        // Takım moralleri: skor tabelasının iki yanında
        BuildMoraleBar(root, manager, Possession.Player, new Vector2(0.125f, 0.782f), new Vector2(0.265f, 0.845f));
        BuildMoraleBar(root, manager, Possession.Opponent, new Vector2(0.735f, 0.782f), new Vector2(0.875f, 0.845f));

        // Oyuncunun eli: altta, hafif binen yelpaze (elde tutma görünümü)
        const float hStep = 0.056f;
        for (int i = 0; i < 5; i++)
        {
            float t = i - 2;
            float x0 = centerX + t * hStep - cardW * 0.5f;
            float yOff = -t * t * 0.0075f;
            var card = Panel(root, $"Card_{i}", new Vector2(x0, 0.04f + yOff), new Vector2(x0 + cardW, 0.04f + cardH + yOff), Color.white);
            card.localRotation = Quaternion.Euler(0f, 0f, -t * 5f);
            card.gameObject.AddComponent<CanvasGroup>();
            var drag = card.gameObject.AddComponent<CardDragDrop>();
            drag.view = BuildCardFace(card, 0.75f);
            ctrl.handCards[i] = drag;
        }

        // Durum mesajı: ekranın ortasına animasyonla gelir (zar sonucu, gol, top kaybı vb.)
        var banner = Panel(root, "StatusBanner", new Vector2(0.27f, 0.36f), new Vector2(0.73f, 0.64f), new Color(0.04f, 0.05f, 0.08f, 0.92f));
        banner.GetComponent<Image>().raycastTarget = false;
        var bannerOutline = banner.gameObject.AddComponent<Outline>();
        bannerOutline.effectColor = new Color(1f, 0.85f, 0.3f, 0.9f);
        bannerOutline.effectDistance = new Vector2(3f, -3f);
        var bannerGroup = banner.gameObject.AddComponent<CanvasGroup>();
        bannerGroup.alpha = 0f;
        bannerGroup.blocksRaycasts = false;
        bannerGroup.interactable = false;
        ctrl.statusBanner = bannerGroup;
        ctrl.resultText = Label(banner, "ResultText", "", 40, new Vector2(0.04f, 0.06f), new Vector2(0.96f, 0.94f), TextAnchor.MiddleCenter);

        // Zar: bütün ekran fırlatma alanı. Zar overlay çekilince ortada belirir; ekranın her yerinden sürükleyip atılır.
        var area = Panel(root, "DiceArea", Vector2.zero, Vector2.one, Color.clear);
        area.GetComponent<Image>().raycastTarget = false;
        var zone = Panel(area, "ThrowZone", Vector2.zero, Vector2.one, Color.clear);
        var zoneGroup = zone.gameObject.AddComponent<CanvasGroup>();
        zoneGroup.blocksRaycasts = false;
        var throwZone = zone.gameObject.AddComponent<DiceThrowZone>();

        var diceRt = Panel(area, "Dice", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white);
        diceRt.sizeDelta = new Vector2(150f, 150f);
        diceRt.anchoredPosition = Vector2.zero;
        var diceGroup = diceRt.gameObject.AddComponent<CanvasGroup>();
        diceGroup.alpha = 0f;
        diceGroup.blocksRaycasts = false;
        var dt = Label(diceRt, "DiceValue", "-", 50, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        dt.color = new Color(0.1f, 0.1f, 0.2f, 1f);
        dt.fontStyle = FontStyle.Bold;
        var dice = diceRt.gameObject.AddComponent<ThrowableDice2D>();
        dice.area = area;
        dice.valueText = dt;
        dice.manager = manager;
        throwZone.dice = dice;
        ctrl.dice = dice;
        ctrl.diceGroup = diceGroup;
        ctrl.throwZone = zoneGroup;

        // Sol altta bilgi ikonu (deste) ve görünmez kart dağıtma noktası; fırlatma alanının üstünde kalsın
        ctrl.deckPile = BuildDeck(root);

        // Takım seçme ve taktik ekranı: maç script'leri kapalı başlar, PreMatchFlow maç başlayınca açar
        var flow = PreMatchBuilder.Build(canvas.transform, art);
        flow.manager = manager;
        flow.match = ctrl;
        flow.tracker = tracker;
        flow.scoreBoard = board;
        var halfTime = flow.GetComponent<HalfTimeFlow>();
        halfTime.manager = manager;
        halfTime.tracker = tracker;
        ctrl.halfTime = halfTime;
        manager.enabled = false;
        ctrl.enabled = false;

        EditorUtility.SetDirty(ctrl);
        Selection.activeGameObject = gameRoot;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        // Eski ayrı MatchTracker sahnesi varsa Build Settings'ten çıkar (takip artık aynı sahnede).
        var scenesList = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenesList.RemoveAll(s => s.path.EndsWith("MatchTracker.unity"));
        EditorBuildSettings.scenes = scenesList.ToArray();
    }

    static void BuildMoraleBar(RectTransform root, MatchTurnManager manager, Possession side, Vector2 aMin, Vector2 aMax)
    {
        var rt = Part(root, $"Morale_{side}", aMin, aMax, new Color(0.05f, 0.08f, 0.14f, 0.92f));
        var bar = rt.gameObject.AddComponent<MoraleBarUI>();
        bar.manager = manager;
        bar.side = side;
        bar.label = Label(rt, "Label", "MORAL 5", 26, new Vector2(0f, 0.46f), Vector2.one, TextAnchor.MiddleCenter);
        bar.label.fontStyle = FontStyle.Bold;
        bar.pips = new Image[MoraleRules.Max];
        for (int i = 0; i < bar.pips.Length; i++)
        {
            float x = (i + 0.5f) / bar.pips.Length * 0.9f + 0.05f;
            var pip = Part(rt, $"Pip_{i}", new Vector2(x, 0.26f), new Vector2(x, 0.26f), Color.white);
            pip.sizeDelta = new Vector2(20f, 20f);
            bar.pips[i] = pip.GetComponent<Image>();
            bar.pips[i].sprite = dotSprite;
        }
    }

    static RectTransform BuildDeck(RectTransform root)
    {
        // Kart dağıtma efektinin çıkış noktası: ekranın altı (görünmez)
        var source = Panel(root, "DealSource", new Vector2(0.5f, -0.25f), new Vector2(0.5f, -0.25f), Color.clear);
        source.GetComponent<Image>().raycastTarget = false;

        // Sol altta bilgi ikonu: tıklayınca kart kategorileri gösterilir
        var info = Panel(root, "InfoButton", Vector2.zero, Vector2.zero, new Color(0.12f, 0.2f, 0.4f, 0.95f));
        info.pivot = Vector2.zero;
        info.sizeDelta = new Vector2(84f, 84f);
        info.anchoredPosition = new Vector2(24f, 24f);
        var infoImg = info.GetComponent<Image>();
        infoImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        var ring = info.gameObject.AddComponent<Outline>();
        ring.effectColor = new Color(1f, 1f, 1f, 0.85f);
        ring.effectDistance = new Vector2(2.5f, -2.5f);
        var icon = Label(info, "Icon", "i", 54, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        icon.fontStyle = FontStyle.Bold;

        var pileBtn = info.gameObject.AddComponent<Button>();
        pileBtn.targetGraphic = infoImg;

        // Tam ekran overlay: deste içeriği burada animasyonlu açılır
        var overlay = Panel(root, "DeckOverlay", Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.8f));
        var group = overlay.gameObject.AddComponent<CanvasGroup>();
        var overlayBtn = overlay.gameObject.AddComponent<Button>();
        overlayBtn.transition = Selectable.Transition.None;
        overlayBtn.targetGraphic = overlay.GetComponent<Image>();

        var title = Label(overlay, "DeckTitle", "KART KATEGORİLERİ", 48, new Vector2(0f, 0.86f), new Vector2(1f, 0.97f), TextAnchor.MiddleCenter);

        var deckUi = new GameObject("DeckUI", typeof(DeckUI)).GetComponent<DeckUI>();
        deckUi.pileButton = pileBtn;
        deckUi.overlayButton = overlayBtn;
        deckUi.overlayGroup = group;
        const int showCount = 5;   // her kategoriden bir kart: Pas, Asist, Atak, Olumsuz, Duran Top
        deckUi.showcaseViews = new CardView[showCount];
        for (int i = 0; i < showCount; i++)
        {
            var c = Panel(overlay, $"ShowCard_{i}", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white);
            c.sizeDelta = new Vector2(165f, 236f);
            c.anchoredPosition = Vector2.zero;
            c.GetComponent<Image>().raycastTarget = false;
            deckUi.showcaseViews[i] = BuildCardFace(c, 1.05f);
        }
        overlay.gameObject.SetActive(false);
        EditorUtility.SetDirty(deckUi);
        return source;
    }

    static CardView BuildCardFace(RectTransform card, float fs)
    {
        var view = card.gameObject.AddComponent<CardView>();
        view.artSet = cardArt;
        view.border = card.GetComponent<Image>();
        view.border.color = new Color(0.85f, 0.7f, 0.2f, 1f);

        var front = Part(card, "Front", Vector2.zero, Vector2.one, new Color(0.12f, 0.12f, 0.16f, 1f));
        front.offsetMin = new Vector2(5f, 5f);
        front.offsetMax = new Vector2(-5f, -5f);
        view.front = front.gameObject;

        var nameBar = Part(front, "NameBar", new Vector2(0f, 0.86f), Vector2.one, new Color(0.18f, 0.18f, 0.26f, 1f));
        view.nameText = Label(nameBar, "Name", "", Mathf.RoundToInt(16 * fs), new Vector2(0.24f, 0f), new Vector2(0.97f, 1f), TextAnchor.MiddleCenter);
        view.nameText.fontStyle = FontStyle.Bold;
        BestFit(view.nameText, 9, Mathf.RoundToInt(16 * fs));

        view.art = Part(front, "Art", new Vector2(0.05f, 0.5f), new Vector2(0.95f, 0.84f), new Color(0.4f, 0.5f, 0.6f, 1f)).GetComponent<Image>();
        view.typeText = Label(view.art.transform, "Type", "", Mathf.RoundToInt(20 * fs), Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        view.typeText.fontStyle = FontStyle.Bold;
        BestFit(view.typeText, 8, Mathf.RoundToInt(20 * fs));

        var desc = Part(front, "DescBox", new Vector2(0.05f, 0.14f), new Vector2(0.95f, 0.47f), new Color(0.95f, 0.92f, 0.82f, 1f));
        view.descText = Label(desc, "Desc", "", Mathf.RoundToInt(12 * fs), new Vector2(0.05f, 0.03f), new Vector2(0.95f, 0.97f), TextAnchor.MiddleCenter);
        view.descText.color = new Color(0.15f, 0.12f, 0.08f, 1f);
        BestFit(view.descText, 8, Mathf.RoundToInt(12 * fs));

        var powerBar = Part(front, "PowerBar", new Vector2(0.05f, 0.02f), new Vector2(0.95f, 0.12f), new Color(0.07f, 0.07f, 0.1f, 1f));
        view.powerText = Label(powerBar, "Power", "", Mathf.RoundToInt(14 * fs), Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        view.powerText.color = new Color(1f, 0.85f, 0.3f, 1f);
        view.powerText.fontStyle = FontStyle.Bold;
        BestFit(view.powerText, 8, Mathf.RoundToInt(14 * fs));

        // Moral bedeli: sol üst köşede yuvarlak rozet
        view.costBadge = Part(front, "CostBadge", new Vector2(-0.07f, 0.83f), new Vector2(0.23f, 1.04f), Color.white).GetComponent<Image>();
        view.costBadge.sprite = dotSprite;
        view.costBadge.preserveAspect = true;
        view.costText = Label(view.costBadge.transform, "Cost", "", Mathf.RoundToInt(22 * fs), Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        view.costText.fontStyle = FontStyle.Bold;
        BestFit(view.costText, 8, Mathf.RoundToInt(22 * fs));

        var back = Part(card, "Back", Vector2.zero, Vector2.one, new Color(0.15f, 0.2f, 0.45f, 1f));
        back.offsetMin = new Vector2(5f, 5f);
        back.offsetMax = new Vector2(-5f, -5f);
        view.back = back.gameObject;
        var frame = Part(back, "Frame", new Vector2(0.1f, 0.07f), new Vector2(0.9f, 0.93f), new Color(0.22f, 0.3f, 0.65f, 1f));
        var bt = Label(frame, "BackText", "D20", Mathf.RoundToInt(30 * fs), Vector2.zero, Vector2.one, TextAnchor.MiddleCenter);
        bt.fontStyle = FontStyle.Bold;
        back.gameObject.SetActive(false);

        return view;
    }

    internal static void BestFit(Text t, int min, int max)
    {
        t.resizeTextForBestFit = true;
        t.resizeTextMinSize = min;
        t.resizeTextMaxSize = max;
    }

    internal static RectTransform Part(Transform parent, string name, Vector2 aMin, Vector2 aMax, Color color)
    {
        var rt = Panel(parent, name, aMin, aMax, color);
        rt.GetComponent<Image>().raycastTarget = false;
        return rt;
    }

    // Kenarlı (9-slice) sprite'ı köşeleri bozmadan uygular
    internal static void SetSprite(Image img, Sprite sprite)
    {
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
    }

    internal static RectTransform Panel(Transform parent, string name, Vector2 aMin, Vector2 aMax, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = color;
        return rt;
    }

    internal static Text Label(Transform parent, string name, string text, int size, Vector2 aMin, Vector2 aMax, TextAnchor anchor)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var t = go.GetComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.alignment = anchor;
        t.color = Color.white;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Truncate;
        t.raycastTarget = false;
        return t;
    }
}
#endif

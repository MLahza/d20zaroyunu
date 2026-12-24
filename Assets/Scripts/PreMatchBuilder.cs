#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static AutoSceneBuilder;

// Takım seçme ve taktik ekranlarını kurar (AutoSceneBuilder çağırır).
public static class PreMatchBuilder
{
    const string TeamFolder = "Assets/Data/Teams";
    static readonly Color Background = new Color(0.04f, 0.10f, 0.08f, 1f);
    static readonly Color Box = new Color(0.09f, 0.17f, 0.14f, 1f);
    internal static readonly Color RowColor = new Color(0.13f, 0.23f, 0.19f, 1f);
    internal static readonly Color Gold = new Color(1f, 0.85f, 0.35f, 1f);
    internal static readonly Color Green = new Color(0.3f, 0.85f, 0.4f, 1f);
    static UIArt art;

    public static PreMatchFlow Build(Transform canvas, UIArt uiArt)
    {
        art = uiArt;
        var teams = AssetDatabase.FindAssets("t:TeamData", new[] { TeamFolder })
            .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p)
            .Select(AssetDatabase.LoadAssetAtPath<TeamData>).ToArray();
        if (teams.Length < 2 || teams.Any(t => t.players.Count != Formation.Size))
            Debug.LogError($"{TeamFolder}: en az 2 takım ve her takımda {Formation.Size} oyuncu olmalı.");

        var root = Panel(canvas, "PreMatchUI", Vector2.zero, Vector2.one, Background);
        var flow = root.gameObject.AddComponent<PreMatchFlow>();
        flow.teamSelect = BuildTeamSelect(root, teams);
        flow.tactics = BuildTactics(root);
        flow.tactics.gameObject.SetActive(false);

        var halfTime = root.gameObject.AddComponent<HalfTimeFlow>();
        halfTime.tactics = flow.tactics;
        halfTime.lockerRoom = LockerRoomBuilder.Build(root, art);
        halfTime.lockerRoom.gameObject.SetActive(false);
        return flow;
    }

    static TeamSelectUI BuildTeamSelect(RectTransform root, TeamData[] teams)
    {
        var screen = Part(root, "TeamSelect", Vector2.zero, Vector2.one, Color.clear);
        var ui = screen.gameObject.AddComponent<TeamSelectUI>();
        Bold(Label(screen, "Title", "TAKIMINI SEÇ", 54, new Vector2(0f, 0.88f), new Vector2(1f, 0.98f), TextAnchor.MiddleCenter));

        const float left = 0.03f, right = 0.60f, gap = 0.015f;
        float width = (right - left + gap) / teams.Length - gap;
        ui.teams = teams;
        ui.cards = new TeamCardUI[teams.Length];
        for (int i = 0; i < teams.Length; i++)
        {
            float x = left + i * (width + gap);
            ui.cards[i] = BuildTeamCard(screen, i, new Vector2(x, 0.22f), new Vector2(x + width, 0.86f));
        }

        ui.rows = BuildRoster(screen, out ui.rosterTitle, null);
        ui.confirmButton = TextButton(screen, "ConfirmButton", "TAKIMI SEÇ", new Vector2(0.215f, 0.07f), new Vector2(0.415f, 0.16f), Green);
        return ui;
    }

    static TeamCardUI BuildTeamCard(RectTransform parent, int index, Vector2 min, Vector2 max)
    {
        var rt = Rounded(Panel(parent, $"Team_{index}", min, max, Box));
        var card = rt.gameObject.AddComponent<TeamCardUI>();
        card.button = rt.gameObject.AddComponent<Button>();
        card.button.targetGraphic = rt.GetComponent<Image>();

        card.frame = Part(rt, "Frame", Vector2.zero, Vector2.one, Gold).GetComponent<Image>();
        SetSprite(card.frame, art.slotFrameSolid);

        card.crest = Part(rt, "Crest", new Vector2(0.15f, 0.52f), new Vector2(0.85f, 0.94f), Color.white).GetComponent<Image>();
        card.crest.preserveAspect = true;
        card.nameText = Bold(Label(rt, "Name", "", 32, new Vector2(0.05f, 0.38f), new Vector2(0.95f, 0.50f), TextAnchor.MiddleCenter));
        BestFit(card.nameText, 18, 32);
        card.bars = BuildBars(rt, new Vector2(0.08f, 0.08f), new Vector2(0.94f, 0.34f), 18);
        return card;
    }

    static TacticsUI BuildTactics(RectTransform root)
    {
        var screen = Part(root, "Tactics", Vector2.zero, Vector2.one, Color.clear);
        var ui = screen.gameObject.AddComponent<TacticsUI>();
        ui.title = Bold(Label(screen, "Title", "TAKTİK", 54, new Vector2(0f, 0.88f), new Vector2(1f, 0.98f), TextAnchor.MiddleCenter));

        var pitch = Part(screen, "Pitch", new Vector2(0.03f, 0.22f), new Vector2(0.60f, 0.86f), Color.white);
        pitch.GetComponent<Image>().sprite = art.tacticsPitch;

        ui.slots = new PositionSlotUI[Formation.Size];
        for (int i = 0; i < Formation.Size; i++) ui.slots[i] = BuildPosition(pitch, i);

        ui.rows = BuildRoster(screen, out var rosterTitle, ui);
        rosterTitle.text = "OYUNCULAR";

        Bold(Label(screen, "TeamLabel", "TAKIM", 28, new Vector2(0.03f, 0.05f), new Vector2(0.11f, 0.19f), TextAnchor.MiddleLeft));
        ui.teamBars = BuildBars(screen, new Vector2(0.11f, 0.05f), new Vector2(0.36f, 0.19f), 22);
        ui.backButton = TextButton(screen, "BackButton", "GERİ", new Vector2(0.63f, 0.03f), new Vector2(0.75f, 0.11f), new Color(0.65f, 0.70f, 0.68f, 1f));
        ui.startButton = TextButton(screen, "StartButton", "MAÇA BAŞLA", new Vector2(0.77f, 0.03f), new Vector2(0.97f, 0.11f), Green);
        ui.startText = ui.startButton.GetComponentInChildren<Text>();

        // Sürüklenen oyuncu: her şeyin üstünde
        var ghostRt = Dot(screen, "DragGhost", Vector2.zero, 84f);
        var ghost = ghostRt.gameObject.AddComponent<DragGhost>();
        ghost.dot = ghostRt.GetComponent<Image>();
        ghost.numberText = Bold(Label(ghostRt, "Number", "", 34, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter));
        foreach (var s in ui.slots) s.drag.ghost = ghost;
        foreach (var r in ui.rows) r.drag.ghost = ghost;
        ghostRt.gameObject.SetActive(false);
        return ui;
    }

    static PositionSlotUI BuildPosition(RectTransform pitch, int index)
    {
        // Bırakma alanı yuvarlaktan geniş
        var area = Panel(pitch, $"Position_{index}", Formation.Board(index), Formation.Board(index), Color.clear);
        area.sizeDelta = new Vector2(170f, 170f);
        var slot = area.gameObject.AddComponent<PositionSlotUI>();
        slot.index = index;
        slot.drag = area.gameObject.AddComponent<PlayerDragSource>();

        var dot = Dot(area, "Dot", new Vector2(0.5f, 0.5f), 84f);
        slot.dot = dot.GetComponent<Image>();
        slot.numberText = Bold(Label(dot, "Number", "+", 34, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter));
        var position = Bold(Label(area, "Position", Formation.Names[index], 20, new Vector2(0f, 0.77f), new Vector2(1f, 0.95f), TextAnchor.MiddleCenter));
        position.color = Gold;
        slot.nameText = Bold(Label(area, "Name", "", 20, new Vector2(0f, 0.05f), new Vector2(1f, 0.23f), TextAnchor.MiddleCenter));
        BestFit(slot.nameText, 14, 20);
        return slot;
    }

    // Sağdaki oyuncu paneli: 7 satır. tactics verilirse satırlar sürüklenebilir.
    static PlayerRowUI[] BuildRoster(RectTransform screen, out Text title, TacticsUI tactics)
    {
        var box = Rounded(Part(screen, "Roster", new Vector2(0.63f, 0.14f), new Vector2(0.97f, 0.86f), Box));
        title = Bold(Label(box, "Title", "", 30, new Vector2(0.04f, 0.91f), new Vector2(0.96f, 0.99f), TextAnchor.MiddleCenter));

        var rows = new PlayerRowUI[Formation.Size];
        const float top = 0.90f, bottom = 0.02f;
        float step = (top - bottom) / rows.Length;
        for (int i = 0; i < rows.Length; i++)
        {
            float y = top - (i + 1) * step;
            var rt = Rounded(Panel(box, $"Player_{i}", new Vector2(0.025f, y + 0.005f), new Vector2(0.975f, y + step - 0.005f), RowColor));
            var row = rt.gameObject.AddComponent<PlayerRowUI>();
            row.group = rt.gameObject.AddComponent<CanvasGroup>();
            if (tactics != null) row.drag = rt.gameObject.AddComponent<PlayerDragSource>();

            var dot = Dot(rt, "Dot", new Vector2(0.08f, 0.5f), 60f);
            row.dot = dot.GetComponent<Image>();
            row.numberText = Bold(Label(dot, "Number", "", 26, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter));
            row.nameText = Bold(Label(rt, "Name", "", 24, new Vector2(0.16f, 0.46f), new Vector2(0.50f, 0.92f), TextAnchor.MiddleLeft));
            BestFit(row.nameText, 16, 24);
            row.infoText = Label(rt, "Info", "", 18, new Vector2(0.16f, 0.10f), new Vector2(0.50f, 0.46f), TextAnchor.MiddleLeft);
            row.infoText.color = Gold;
            row.bars = BuildBars(rt, new Vector2(0.51f, 0.08f), new Vector2(0.98f, 0.92f), 16);
            rows[i] = row;
        }
        return rows;
    }

    static StatBars BuildBars(Transform parent, Vector2 min, Vector2 max, int fontSize)
    {
        var rt = Part(parent, "Bars", min, max, Color.clear);
        var bars = rt.gameObject.AddComponent<StatBars>();
        bars.power = BuildBar(rt, "GÜÇ", 2, fontSize, new Color(0.95f, 0.45f, 0.25f, 1f));
        bars.defense = BuildBar(rt, "SAVUNMA", 1, fontSize, new Color(0.35f, 0.65f, 1f, 1f));
        bars.tactic = BuildBar(rt, "TAKTİK", 0, fontSize, new Color(0.45f, 0.85f, 0.45f, 1f));
        return bars;
    }

    static StatBar BuildBar(RectTransform parent, string label, int row, int fontSize, Color color)
    {
        var rt = Part(parent, label, new Vector2(0f, row / 3f), new Vector2(1f, (row + 1) / 3f), Color.clear);
        var bar = rt.gameObject.AddComponent<StatBar>();
        var labelText = Label(rt, "Label", label, fontSize, Vector2.zero, new Vector2(0.34f, 1f), TextAnchor.MiddleLeft);
        labelText.horizontalOverflow = HorizontalWrapMode.Overflow;
        labelText.verticalOverflow = VerticalWrapMode.Overflow;
        var track = Part(rt, "Track", new Vector2(0.37f, 0.28f), new Vector2(0.86f, 0.72f), new Color(0f, 0f, 0f, 0.45f));
        bar.fill = Part(track, "Fill", Vector2.zero, new Vector2(0.5f, 1f), color);
        bar.valueText = Bold(Label(rt, "Value", "0", fontSize, new Vector2(0.87f, 0f), Vector2.one, TextAnchor.MiddleRight));
        bar.valueText.verticalOverflow = VerticalWrapMode.Overflow;
        return bar;
    }

    internal static RectTransform Dot(Transform parent, string name, Vector2 anchor, float size)
    {
        var rt = Part(parent, name, anchor, anchor, Color.white);
        rt.sizeDelta = new Vector2(size, size);
        rt.GetComponent<Image>().sprite = art.playerDot;
        return rt;
    }

    internal static Button TextButton(Transform parent, string name, string text, Vector2 min, Vector2 max, Color color)
    {
        var rt = Rounded(Panel(parent, name, min, max, color));
        var button = rt.gameObject.AddComponent<Button>();
        button.targetGraphic = rt.GetComponent<Image>();
        var colors = button.colors;
        colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
        button.colors = colors;
        Bold(Label(rt, "Text", text, 30, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter)).color = new Color(0.05f, 0.12f, 0.07f, 1f);
        return button;
    }

    internal static RectTransform Rounded(RectTransform rt)
    {
        SetSprite(rt.GetComponent<Image>(), art.slotFill);
        return rt;
    }

    internal static Text Bold(Text t)
    {
        t.fontStyle = FontStyle.Bold;
        return t;
    }
}
#endif

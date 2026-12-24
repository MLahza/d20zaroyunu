#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using static AutoSceneBuilder;
using static PreMatchBuilder;

// Soyunma odası ekranını kurar (PreMatchBuilder çağırır).
public static class LockerRoomBuilder
{
    static readonly Color Shade = new Color(0.05f, 0.10f, 0.09f, 0.88f);
    static readonly Color BenefitColor = new Color(0.55f, 0.95f, 0.6f, 1f);
    static readonly Color CostColor = new Color(1f, 0.6f, 0.5f, 1f);

    public static LockerRoomUI Build(RectTransform root, UIArt art)
    {
        var screen = Part(root, "LockerRoom", Vector2.zero, Vector2.one, Color.white);
        screen.GetComponent<Image>().sprite = art.lockerRoom;
        var ui = screen.gameObject.AddComponent<LockerRoomUI>();

        Bold(Label(screen, "Title", "SOYUNMA ODASI", 54, new Vector2(0.2f, 0.90f), new Vector2(0.8f, 0.99f), TextAnchor.MiddleCenter));
        ui.scoreText = Bold(Label(screen, "Score", "", 30, new Vector2(0.03f, 0.83f), new Vector2(0.45f, 0.89f), TextAnchor.MiddleLeft));
        ui.rightsText = Bold(Label(screen, "Rights", "", 30, new Vector2(0.75f, 0.83f), new Vector2(0.97f, 0.89f), TextAnchor.MiddleRight));
        ui.rightsText.color = Gold;

        ui.talks = new TalkCardUI[3];
        for (int i = 0; i < ui.talks.Length; i++) ui.talks[i] = BuildTalk(screen, (TalkType)i, 0.03f + i * 0.32f);

        var resultBox = Rounded(Part(screen, "Result", new Vector2(0.03f, 0.16f), new Vector2(0.97f, 0.41f), Shade));
        ui.dice = BuildDice(resultBox);
        ui.messageText = Label(resultBox, "Message", "", 28, new Vector2(0.24f, 0.08f), new Vector2(0.97f, 0.92f), TextAnchor.MiddleLeft);
        ui.messageText.supportRichText = true;

        ui.tacticsButton = TextButton(screen, "TacticsButton", "TAKTİK TAHTASI", new Vector2(0.03f, 0.04f), new Vector2(0.23f, 0.12f), Gold);
        ui.continueButton = TextButton(screen, "ContinueButton", "İKİNCİ YARIYA ÇIK", new Vector2(0.75f, 0.04f), new Vector2(0.97f, 0.12f), Green);
        return ui;
    }

    static TalkCardUI BuildTalk(RectTransform screen, TalkType type, float x)
    {
        var rt = Rounded(Panel(screen, $"Talk_{type}", new Vector2(x, 0.44f), new Vector2(x + 0.30f, 0.81f), Color.white));
        var card = rt.gameObject.AddComponent<TalkCardUI>();
        card.type = type;
        card.button = rt.gameObject.AddComponent<Button>();
        card.button.targetGraphic = rt.GetComponent<Image>();
        var colors = card.button.colors;
        colors.normalColor = colors.selectedColor = new Color(0.10f, 0.24f, 0.20f, 1f);
        colors.highlightedColor = new Color(0.15f, 0.36f, 0.29f, 1f);
        colors.pressedColor = new Color(0.08f, 0.18f, 0.15f, 1f);
        colors.disabledColor = new Color(0.12f, 0.14f, 0.14f, 0.9f);
        card.button.colors = colors;

        Bold(Label(rt, "Name", TeamTalk.Name(type), 32, new Vector2(0.05f, 0.78f), new Vector2(0.95f, 0.96f), TextAnchor.MiddleCenter));
        Label(rt, "Benefit", "+ " + TeamTalk.Benefit(type), 22, new Vector2(0.08f, 0.50f), new Vector2(0.92f, 0.76f), TextAnchor.MiddleCenter).color = BenefitColor;
        Label(rt, "Cost", "- " + TeamTalk.Cost(type), 22, new Vector2(0.08f, 0.23f), new Vector2(0.92f, 0.49f), TextAnchor.MiddleCenter).color = CostColor;
        card.bonusText = Bold(Label(rt, "Bonus", "", 26, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.20f), TextAnchor.MiddleCenter));
        card.bonusText.color = Gold;
        return card;
    }

    static LockerDice BuildDice(RectTransform parent)
    {
        var holder = Part(parent, "Dice", new Vector2(0.12f, 0.5f), new Vector2(0.12f, 0.5f), Color.clear);
        holder.sizeDelta = new Vector2(190f, 190f);
        var dice = holder.gameObject.AddComponent<LockerDice>();

        var ballGo = new GameObject("Ball3D", typeof(RectTransform), typeof(CanvasRenderer));
        var ballRt = (RectTransform)ballGo.transform;
        ballRt.SetParent(holder, false);
        ballRt.anchorMin = Vector2.zero;
        ballRt.anchorMax = Vector2.one;
        ballRt.offsetMin = ballRt.offsetMax = Vector2.zero;
        dice.ball = ballGo.AddComponent<D20Ball3D>();
        dice.ball.raycastTarget = false;

        dice.valueText = Bold(Label(holder, "Value", "", 38, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter));
        dice.valueText.color = new Color(0.08f, 0.08f, 0.1f, 1f);
        return dice;
    }
}
#endif

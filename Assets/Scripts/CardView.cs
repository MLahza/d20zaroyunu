using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    public Image border;
    public GameObject front;
    public GameObject back;
    public Image art;
    public CardArtSet artSet;   // kart görselleri (AutoSceneBuilder bağlar)
    public Text nameText;
    public Text typeText;
    public Text descText;
    public Text powerText;
    public Text costText;       // sol üst köşedeki moral bedeli
    public Image costBadge;

    static readonly Color BorderPositive = new Color(0.85f, 0.7f, 0.2f, 1f);
    static readonly Color BorderNegative = new Color(0.75f, 0.2f, 0.2f, 1f);
    static readonly Color CostColor = new Color(0.12f, 0.45f, 0.85f, 1f);
    static readonly Color CostLocked = new Color(0.8f, 0.2f, 0.2f, 1f);
    static readonly Color BorderBack = new Color(0.85f, 0.85f, 0.9f, 1f);

    public void Show(CardData card)
    {
        front.SetActive(true);
        back.SetActive(false);

        border.color = card.isNegative ? BorderNegative : BorderPositive;
        Color typeColor = card.isSetPiece ? SetPieceColor : TypeColor(card.cardType);
        art.sprite = artSet != null ? artSet.Get(card) : card.art;
        art.color = Color.white;
        SetupTypeRibbon(typeColor);
        // Üst şeritte tür (PAS/ASİST/ATAK), resmin altındaki renkli şeritte kart adı.
        nameText.text = card.isSetPiece ? "DURAN TOP" : TypeLabel(card.cardType);
        typeText.text = card.cardName;
        descText.text = card.description;
        costBadge.gameObject.SetActive(!card.isNegative);
        costBadge.color = CostColor;
        costText.text = card.moraleCost.ToString();
        powerText.text = card.isNegative ? EffectLabel(card.negativeEffect) : $"GÜÇ {card.powerValue}";
        powerText.color = card.isNegative ? new Color(1f, 0.45f, 0.4f, 1f) : new Color(1f, 0.85f, 0.3f, 1f);
    }

    Image ribbon;

    // Editör, gizli alanları domain reload sırasında boş dizi olarak geri yükler: serileştirilmesin
    [System.NonSerialized] Text[] scaledTexts;
    [System.NonSerialized] int[] baseMax, baseMin;

    // Kart gerçek boyutuyla büyütülünce (slotta) yazıların en büyük/en küçük boyutları da aynı oranda büyür.
    public void SetTextScale(float k)
    {
        if (scaledTexts == null || scaledTexts.Length == 0)
        {
            scaledTexts = new[] { nameText, typeText, descText, powerText, costText };
            baseMax = new int[scaledTexts.Length];
            baseMin = new int[scaledTexts.Length];
            for (int i = 0; i < scaledTexts.Length; i++)
            {
                if (scaledTexts[i] == null) continue;
                baseMax[i] = scaledTexts[i].resizeTextMaxSize;
                baseMin[i] = scaledTexts[i].resizeTextMinSize;
            }
        }
        for (int i = 0; i < scaledTexts.Length; i++)
        {
            var t = scaledTexts[i];
            if (t == null) continue;
            t.resizeTextMaxSize = Mathf.Max(1, Mathf.RoundToInt(baseMax[i] * k));
            t.resizeTextMinSize = Mathf.Max(1, Mathf.RoundToInt(baseMin[i] * k));
            t.fontSize = t.resizeTextMaxSize;
        }
    }

    public static readonly Color SetPieceColor = new Color(0.55f, 0.35f, 0.8f);
    static readonly Color BorderUnplayable = new Color(0.45f, 0.45f, 0.48f, 1f);

    // Elde kart topun o anki durumuna uymuyorsa gri ve "UYUMSUZ" görünür (yine de oynanabilir, ama zar ona gelirse atak biter).
    public void SetPlayable(bool playable)
    {
        if (!playable) Dim("UYUMSUZ");
    }

    // Takımın morali karta yetmiyor: kart oynanamaz
    public void SetLocked()
    {
        Dim("MORAL YETMİYOR");
        costBadge.color = CostLocked;
    }

    void Dim(string reason)
    {
        border.color = BorderUnplayable;
        art.color = new Color(0.55f, 0.55f, 0.55f, 1f);
        if (ribbon != null) ribbon.color = new Color(0.35f, 0.35f, 0.38f, 0.92f);
        powerText.text = reason;
        powerText.color = new Color(0.75f, 0.75f, 0.78f, 1f);
    }

    // Tür yazısı resmin ortası yerine alt kısımda renkli bir şeritte durur, şema görünür kalır.
    void SetupTypeRibbon(Color typeColor)
    {
        if (ribbon == null)
        {
            var go = new GameObject("TypeRibbon", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(art.transform, false);
            var rrt = (RectTransform)go.transform;
            rrt.anchorMin = Vector2.zero;
            rrt.anchorMax = new Vector2(1f, 0.26f);
            rrt.offsetMin = rrt.offsetMax = Vector2.zero;
            ribbon = go.GetComponent<Image>();
            ribbon.raycastTarget = false;

            var trt = typeText.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = new Vector2(1f, 0.26f);
            trt.offsetMin = trt.offsetMax = Vector2.zero;
            typeText.transform.SetAsLastSibling();
            typeText.color = Color.white;
            if (typeText.GetComponent<Outline>() == null)
                typeText.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.6f);
        }
        ribbon.color = new Color(typeColor.r * 0.85f, typeColor.g * 0.85f, typeColor.b * 0.85f, 0.92f);
    }

    public void ShowBack()
    {
        front.SetActive(false);
        back.SetActive(true);
        border.color = BorderBack;
    }

    public static Color TypeColor(CardType t)
    {
        switch (t)
        {
            case CardType.Pass: return new Color(0.25f, 0.5f, 0.85f);
            case CardType.Dribble: return new Color(0.25f, 0.7f, 0.35f);
            case CardType.Shot: return new Color(0.95f, 0.55f, 0.15f);
            case CardType.Tactic: return new Color(0.6f, 0.35f, 0.8f);
            case CardType.Defense: return new Color(0.4f, 0.5f, 0.6f);
            case CardType.Attack: return new Color(0.85f, 0.2f, 0.2f);
            case CardType.Foul: return new Color(0.42f, 0.13f, 0.2f);
            case CardType.Assist: return new Color(0.2f, 0.75f, 0.75f);
            default: return new Color(0.8f, 0.25f, 0.25f);
        }
    }

    static string TypeLabel(CardType t)
    {
        switch (t)
        {
            case CardType.Pass: return "PAS";
            case CardType.Dribble: return "ÇALIM";
            case CardType.Shot: return "ŞUT";
            case CardType.Tactic: return "TAKTİK";
            case CardType.Defense: return "SAVUNMA";
            case CardType.Attack: return "ATAK";
            case CardType.Assist: return "ASİST";
            case CardType.Foul: return "OLUMSUZ";
            default: return "FAUL";
        }
    }

    static string EffectLabel(NegativeEffect e)
    {
        switch (e)
        {
            case NegativeEffect.CounterAttack: return "RAKİP KONTRA";
            case NegativeEffect.Reset: return "ATAK BAŞA";
            default: return "TOP RAKİBE";
        }
    }
}

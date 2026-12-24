using UnityEngine;

// Bir kartın tüm verisi: nerede oynanır, top nereye gider, kombo, şut ihtimali, sıklık.
// Kural kodu (ZoneRules, ComboRules, HandDealer, ShotRules) sadece bu alanları okur.
[CreateAssetMenu(fileName = "NewCard", menuName = "D20Football/Card")]
public class CardData : ScriptableObject
{
    public string id;
    public string cardName;
    [TextArea] public string description;
    public CardType cardType;
    public int powerValue;
    public int moraleCost;        // oynamak için gereken takım morali (MoraleRules); olumsuz kartta 0
    public Sprite art;            // kart görseli (placeholder; boşsa kodla çizilen şema)

    [Header("Nerede oynanır")]
    public Zone[] zones = { };
    public BallReq ball = BallReq.Ground;
    public LaneReq lane = LaneReq.Any;
    public SetPiece setPiece = SetPiece.None;   // duran top kartı ise hangi duran top

    [Header("Top nereye gider")]
    public ZoneMove zoneMove = ZoneMove.Stay;
    public Zone zoneTarget;                     // zoneMove = To ise
    public LaneMove laneMove = LaneMove.Keep;
    public BallHeight ballOut = BallHeight.Ground;
    public bool forward;                        // ileri pas: sonrasında ofsayt riski

    [Header("Kombo ve dağıtım")]
    public string[] comboFrom = { };            // bu kartlardan sonra oynanırsa kombo
    public float weight = 3f;                   // ele gelme sıklığı
    public bool safe;                           // güvenli kart: her elde bir tane
    public float xg;                            // şutsa gol ihtimali

    [Header("Olumsuz kart")]
    public bool isNegative;
    public NegativeEffect negativeEffect;
    public NegativeTrigger trigger;
    [TextArea] public string note;              // ne zaman gelir (bilgi ekranı)

    public bool isSetPiece => setPiece != SetPiece.None;
    public bool IsShot => cardType == CardType.Attack;
}

using UnityEngine;

// Arayüz görsel kütüphanesi: tüm UI sprite'ları burada. Görseli değiştirmek için
// Assets/Art/Placeholders altındaki PNG'yi değiştir ya da buraya başka sprite sürükle.
[CreateAssetMenu(fileName = "UIArt", menuName = "D20 Football/UI Art")]
public class UIArt : ScriptableObject
{
    [Header("Slot")]
    public Sprite slotFill;          // slot zemini (9-slice)
    public Sprite slotFrameDashed;   // boş slot çerçevesi (9-slice, kenarlar tekrarlanır)
    public Sprite slotFrameSolid;    // dolu slot çerçevesi (9-slice)
    public Sprite slotBadge;         // zar aralığı rozeti (9-slice)

    [Header("Skor Tabelası")]
    public Sprite boardPanel;        // yan paneller
    public Sprite boardCenter;       // orta skor/süre paneli

    [Header("Takım ve Taktik Ekranı")]
    public Sprite playerDot;         // oyuncu yuvarlağı (takım rengiyle boyanır)
    public Sprite tacticsPitch;      // taktik ekranının sahası
    public Sprite lockerRoom;        // soyunma odası arka planı
}

# CHANGELOG

## 2026-12-24 — Oyuncu Formu Kaldırıldı

### Güncellendi
- Oyuncuya özel form (eski oyuncu morali) tamamen kaldırıldı: gol ihtimaline, riskli kart sayısına ve sonuç mesajlarına etkisi yok. `FormRowUI.cs` silindi.
- Soyunma odası: birebir konuşma ve oyuncu listesi kalktı, hak 3 → 2 (takım konuşması ve taktik tahtası). Konuşma kartları tüm genişliğe yayıldı.
- Takım konuşmasında 18-20 sadece etkiyi iki katına çıkarır, 1-4 sadece faydayı siler.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı, ardından Ctrl+S. Oyun içinde test edilmedi.

## 2026-12-24 — Takım Morali (Mana) ve 5 Saha Bloğu

### Eklendi
- **Takım morali** (`MoraleRules.cs`): Topun bölgesine bağlıdır, iki takımın toplamı hep 10'dur. Hücum eden takım için Kale 1, Defans 3, Orta saha 5, Hücum sahası 7, Forvet sahası 9; savunan takım kalanını alır.
- **Moral bedeli** (`CardData.moraleCost`, `CardLibrary`): Her kartın 1-9 arası bedeli var, sol üst köşesinde yazar. Moral yetmiyorsa kart kilitlidir, slota konamaz; onun yerine bir slot boş kalır ve zar oraya gelirse hamle başarısız olur. Rakip için de geçerli.
- **Moral göstergesi** (`MoraleBarUI.cs`): Skor tabelasının iki yanında, 9 noktalı.
- Sahada 5 eşit blok: soluk ayırma çizgileri, topun olduğu blok hafif parlak.

### Güncellendi
- Bölge adları: Kale, Defans, Orta saha, Hücum sahası, Forvet sahası.
- Uzun Top artık kaleden, Dikine Pas defanstan, Ara Pası orta sahadan oynanamaz (moral yetmez).
- ONAYLA, kilitli olmayan bütün kartlar yerleşince çıkar.
- Önceki oyuncu moralinin adı **form** oldu (`FormRowUI.cs`, `MatchTeam.cs`); etkileri aynı.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı, ardından Ctrl+S. Oyun içinde test edilmedi.

## 2026-12-24 — Soyunma Odası ve Moral

### Eklendi
- **Soyunma odası** (`HalfTimeFlow.cs`, `LockerRoomUI.cs`, `LockerRoomBuilder.cs`): Devre arasında açılır. 3 hak vardır; takım konuşması (bir kez), oyuncuyla birebir konuşma ve diziliş değişikliği birer hak harcar.
- **Takım konuşması** (`TeamTalk.cs`, `TalkCardUI.cs`, `LockerDice.cs`): Etkisi ikinci yarı boyunca sürer, gücünü d20 belirler (1-4 ters teper, 5-9 yarım, 10-17 tam, 18-20 iki kat).
  - Ateşle: gol ihtimali +%8, bedeli eline daha çok riskli kart gelmesi.
  - Sakinleştir: paslar %35 ihtimalle baskıyı artırmaz, bedeli gol ihtimali -%3.
  - Taktik ver: kombo kartları iki kat sık gelir, bedeli rakibin gol ihtimali +%3.
  - Zar bonusu: takımın ilgili özelliği (güç, savunma, taktik) 50'nin üstündeki her 5 puan için +1. Skora uyan konuşma +2 (gerideyken Ateşle, öndeyken Sakinleştir, berabereyken Taktik ver).
- **Moral** (`MatchTeam.cs`, `MoraleRowUI.cs`): Her oyuncu Kötü, Normal ya da İyi. Gol atan, kombo yapan ve kurtarış yapan kaleci yükselir; olumsuz kart oynayan ve gol yiyen kaleci düşer. Şutu çekenin morali gol ihtimalini ±%5, takımın toplam morali riskli kart sayısını etkiler. İki takımda da işler.
- `Formation.PlayerAt`: Kartı oynayan oyuncu, topun olduğu bölge ve kulvara göre bulunur. Gol mesajında golü atan yazar.
- Placeholder görsel: `locker_room` (`Assets/Art/Placeholders`).

### Güncellendi
- `MatchTurnManager`, `HandDealer`, `ShotRules`: Moral ve konuşma etkilerini `MatchTeam`'den okur. Baskı uyarısı sadece baskı artınca yazar.
- `TacticsUI`: Mevcut dizilişle açılabilir. `PreMatchFlow`: maç başlayınca taktik ekranını devre arasına bırakır.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı, ardından Ctrl+S. Oyun içinde test edilmedi.
- Rakip takım devre arasında konuşma yapmaz.

## 2026-12-15 — Daha Hızlı Oyun Akışı

### Güncellendi
- `SlotRowAnimator.cs`: Kartların aşağı inmesi ve ortaya gelmesi 0.5 → 0.25 sn, gelen kartın belirmesi 0.3 → 0.2 sn.
- `ThrowableDice2D.cs`: Zar iyice yavaşlayınca durmuş sayılır, son sürünme beklenmez (`SettleSpeed` 0.1 → 0.5, artık sabit). Yüzün öne dönmesi 0.3 → 0.18 sn.
- `DraftUIController.cs`: Zar durduktan sonra sonuç gösterimi toplam 2.95 → 1.2 sn. ONAYLA sonrası bekleme 0.5 → 0.1 sn, zarın belirmesi 0.25 → 0.15 sn, gelen karttan sonra mesaja kadar 1.2 → 0.8 sn.

### Not
- Bu değişiklik için sahneyi yeniden kurmak gerekmez. Oyun içinde test edilmedi.

## 2026-12-15 — Kartlar Zar Sırasında Görünür Kalır, Gelen Kart Belli Olur

### Eklendi
- `SlotRowAnimator.cs`: ONAYLA'dan sonra kartlar kaybolmaz; küçülüp altta, el konumunda düz sıra olur (zar aralıkları üstlerinde görünür). Zar durunca kartlar ortaya gelir, gelen kart hafifçe yükselir, diğerleri kararır.
- `SlotUI.SetShade`: Gelmeyen kartları karartan katman.

### Güncellendi
- `DraftUIController.cs`: Sıra artık zar → kartlar ortada → gelen kart → sonuç mesajı → yeni el. Overlay kaydırma kodu `SlotRowAnimator`'a taşındı. RASTGELE DİZ butonu sadece dizme sırasında görünür.
- Rakibin kartları da aynı şekilde kendi eline (üste) düz sıra olarak döner.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı, ardından Ctrl+S. Oyun içinde test edilmedi.

## 2026-12-15 — Takım Seçme ve Taktik Ekranı

### Eklendi
- **Takım ve oyuncu sistemi** (`TeamData.cs`, `PlayerData.cs`): 3 takım (Mavi Şimşekler, Kızıl Kartallar, Kara Panterler), her takımda 7 oyuncu. Her oyuncuda güç, savunma ve taktik (0-100) var; en yükseği oyuncunun ağırlığıdır. İsimler ve değerler rastgele, `Assets/Data/Teams` altındaki dosyalardan Inspector'da düzenlenir.
- **Takım seçme ekranı** (`TeamSelectUI.cs`, `TeamCardUI.cs`): Solda takımlar (arma, isim, ortalamalar), sağda incelenen takımın oyuncuları ve özellik çubukları.
- **Taktik ekranı** (`TacticsUI.cs`, `PositionSlotUI.cs`, `PlayerRowUI.cs`, `PlayerDragSource.cs`, `DragGhost.cs`): Oyuncular listeden sahadaki 7 mevkiye sürüklenir (Kaleci, Sol Bek, Stoper, Sağ Bek, Sol Orta, Sağ Orta, Forvet). Sahadaki iki oyuncu yer değiştirebilir. Altta takım çubukları dolar, 7 mevki dolunca MAÇA BAŞLA açılır.
- `PreMatchFlow.cs`: Takım seç → taktik → maç akışı. Rakip, kalan takımlardan rastgele seçilir. Maç saati maç başlayınca işler.
- `Formation.cs`: 7 kişilik diziliş (1-3-2-1), mevki adları ve yerleri. `StatBar.cs`, `StatBars.cs`: özellik çubukları.
- `PreMatchBuilder.cs`: Yeni ekranları kurar, `AutoSceneBuilder` çağırır.
- Placeholder görseller: `crest_blue`, `crest_red`, `crest_black`, `player_dot`, `tactics_pitch` (`Assets/Art/Placeholders`).

### Güncellendi
- `MatchTracker.cs`: Takım başına 5 yerine 7 nokta. Noktalar takım rengini ve yerleştirilen oyuncunun numarasını alır, diziliş `Formation`'dan okunur.
- `ScoreBoardUI.cs`: Takım adları ve renkleri gösterilir.
- `UIArt.cs`: `playerDot` ve `tacticsPitch` alanları.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı, ardından Ctrl+S.
- Oyuncu özellikleri ve mevki seçimi henüz maç sonucunu etkilemiyor. Oyun içinde test edilmedi.

## 2026-12-14 — 5 Bölgeli Saha, Yeni Kartlar ve Kombo Sistemi

### Eklendi
- **5 bölge** (arka planda, sahada yazılmaz): Savunma → Ön Savunma → Orta Saha → Atak → İleri Atak (`PlayState.cs`, `Zone`). Top kaybında bölge aynalanır: senin savunman rakibin ileri atağıdır.
- **Yeni deste** (`CardLibrary.cs`): Bölgelere göre 24 olumlu kart ve 11 olumsuz kart. Olumsuz kartların 5'i bölgeye özel (Hatalı Geri Pas, Pas Arası, Faul, Ofsayt, Kaleci Çıkışı), 6'sı genel. Duran top kartları korundu.
- **Kombo** (`ComboRules.cs`): Kart, bağlı olduğu karttan sonra oynanırsa kombo olur. Kombo +1 güç verir, şutta gol ihtimalini +%10 artırır, pasta rakip baskısını sıfırlar. Ekranda "KOMBO!" mesajı çıkar. Dağıtımda kombo yapan kartlar daha sık gelir.
  Zincirler: Kanat Açılımı → Bindirme → Kanat Ortası → Kafa Vuruşu · Top Taşıma → Duvar Pası → Ara Pası → Plase Şut · Uzun Top → Kafa İndirme → Vole · Çapraz Pas → Yerden Orta → Tek Vuruş.
- **Kart verisi** (`CardData.cs`): Her kartın nerede oynandığı, topun nereye gittiği, kombo kartları, sıklık, gol ihtimali ve olumsuz kartın ne zaman geldiği artık kartın kendi alanlarında (Inspector'dan düzenlenebilir).
- **Kart görselleri** (`CardArtSet.cs`, `Assets/Art/CardArtSet.asset`): Her kartın görseli `Assets/Art/Placeholders/Cards/<Kart Adı>.png`. Listede olmayan yeni bir kart, kendi kategorisinin görselini alır (`_Pas`, `_Asist`, `_Atak`, `_Olumsuz`, `_DuranTop`).

### Güncellendi
- `CardRules.cs` (439 satır) bölündü: `ZoneRules` (uygunluk, topun yeni durumu, aynalama), `ComboRules`, `ShotRules` (şut sonucu), `HandDealer` (el dağıtımı, baskı), `CardInfo` (bilgi ekranı metni, karttan üretilir).
- `MatchTurnManager`: Faz sistemi (`AttackPhase`) kaldırıldı. Faul, penaltı, korner ve direk durumları yeni bölgelere uyarlandı.
- `CardSlot`: Kullanılmayan faz kontrolü kaldırıldı.
- `MatchTracker`: Top 5 bölgeye göre konumlanır. Bölge adı yazılmaz, sadece kulvar, havada ve baskı bilgisi görünür.
- `DeckUI`: PAS kategorisinin örnek kartı artık Kanat Açılımı.

### Kaldırıldı
- `CardArt.cs` (kart şemalarını kodla çiziyordu): Görseller PNG'ye aktarıldı.
- `PlaceholderExporter.cs`: Tek seferlik dışa aktarma tamamlandı.
- Eski kartlar: Geri Pas, Uzun Pas, Kafa Pası, Topuk Pası, Gol Pası, Aşırtma.

### Not
- Sahne kuruldu (Tools > Setup Full Game Scene), kaydetmek için Ctrl+S. Oyun içinde test edilmedi.

## 2026-12-14 — UI Görselleri Dosyaya Taşındı (UIArt)

### Eklendi
- `UIArt.cs`: UI sprite kütüphanesi (ScriptableObject, `Assets/Art/UIArt.asset`). Slot zemini, kesikli ve düz çerçeve, rozet, skor tabelası yan ve orta panelleri. Görsel değiştirmek için `Assets/Art/Placeholders` altındaki PNG değiştirilir ya da Inspector'dan başka sprite atanır.

### Güncellendi
- `SlotUI.cs`, `ScoreBoardUI.cs`: Çalışma anında doku çizen kod kaldırıldı. Sprite'lar UIArt'tan okunur.
- `AutoSceneBuilder.cs`: UIArt ve CardArtSet'i yükler; slot, skor tabelası ve kart yüzlerine bağlar. Bulamazsa hata verip durur.

## 2026-12-04 — Slot Görünümü

### Güncellendi
- `AutoSceneBuilder.cs`: Slotlar kartla aynı en/boy oranında. Kart slota boşluk kalmadan oturur. Zar aralığı, slotun üstünde "ZAR 0-4" rozeti olarak gösterilir. Boş slotun ortasında soluk aralık ve "KART BIRAK" yazısı vardır.
- `SlotUI.cs`: Slotun köşeleri yuvarlak, zemini koyu yarı saydam. Boş slotta açık yeşil kesikli çerçeve, dolu slotta altın düz çerçeve görünür. Zar sonucunda çerçeve yeşil ya da kırmızı yanar. Dokular çalışma anında üretilir.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı (bu oturumda çalıştırıldı, sahne kaydedilmedi: Ctrl+S).

## 2026-12-04 — 90 Dakikalık Maç Saati (Gerçekte 7 dk)

### Güncellendi
- `MatchTurnManager.cs`: Maç süresi gerçekte 420 sn (devre başına 210 sn). Ekranda 00:00'dan 90:00'a ilerleyen maç dakikası gösterilir (`GameClockText`). İlk yarıda saat 45:00'te durur ve devre arası beklenir (`HalfTimePending`, `OnHalfTime`). `StartSecondHalf()` ikinci yarıyı başlatır, santrayı rakip yapar.
- `ScoreBoardUI.cs`: Saat "dd:ss" maç dakikasını gösterir. Her devrenin son 5 dakikasında kırmızı yanıp söner.
- `DraftUIController.cs`: Hamle sonunda ilk yarı bittiyse "İLK YARI SONA ERDİ" mesajı ve skor gösterilir. Mesaj kapanınca ikinci yarı rakibin santrasıyla başlar.

## 2026-12-04 — Kart Kategorileri Ekranı

### Güncellendi
- `DeckUI.cs`: "i" butonu artık tüm desteyi değil, her kategoriden bir örnek kartı tek sırada açar: PAS (Ara Pası), ASİST (Kanat Ortası), ATAK (Plase Şut), OLUMSUZ (Ofsayt), DURAN TOP (Korner). Bir karta tıklayınca kart ekranın soluna büyüyerek gelir, diğerleri solar, sağda bilgi paneli açılır. Karta ya da arka plana tıklayınca sıraya döner; sıradayken arka plana tıklayınca ekran kapanır. Kartlar ölçek yerine gerçek boyut + yazı boyutuyla büyür (yazılar net).
- `AutoSceneBuilder.cs`: Kategori ekranı için 5 kart üretilir, başlık "KART KATEGORİLERİ".

### Eklendi
- `CardRules.UsageInfo(kart)`: Bilgi paneli metni: kategori, açıklama, güç; nerede kullanılır (bölge, top yerde/havada/bire bir, kanat/merkez, duran top); ne yapar (şutlarda gol ihtimali, pas/asistlerde topun gideceği yer, ileri pasta ofsayt riski); sıklık. Olumsuz kartlarda ne olur ve ne zaman gelir.
- `CardRules.CategoryName` / `CategoryInfo`.

### Düzeltildi
- `CardView.SetTextScale`: Editör, gizli dizileri domain reload sonrası boş dizi olarak geri yüklediği için kart yazıları hiç büyümüyordu (slottaki ve büyütülen kartlar). Diziler `[NonSerialized]` yapıldı, boş dizi de yeniden kurulur.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı (bu oturumda çalıştırıldı).

## 2026-12-04 — Zar Sonucu Ortada Büyütülür

### Eklendi
- `ThrowableDice2D.Present(zoom, süre)` / `EndPresent()`: Zar durunca ekranın ortasına kayıp büyür (hafif taşıp oturan geçiş). Gösterim sırasında fizik takibi durur, yüzün öne dönme animasyonu sürer.
- `DraftUIController.ShowDiceResult()`: Yüz öne döndükten sonra (0.3 sn) zar 0.4 sn'de 2.4 kat büyüyerek ortaya gelir, 2 sn ekranda kalır, 0.25 sn'de solup kaybolur; ardından sonuç mesajı gelir.

### Düzeltildi
- `ThrowableDice2D.SetLocked`: Sonuç gösterilirken zar gri (kilitli) tonda karartılmaz; sayı okunaklı kalır.

### Kaldırıldı
- `DraftUIController.DiceShowPause` (yerine `DiceSnapWait`, `DiceZoom`, `DiceZoomTime`, `DiceResultHold`, `DiceFadeTime`).

## 2026-12-04 — 3B Futbol Topu Zar

### Eklendi
- `D20Ball3D.cs`: Zarın yeni görüntüsü. İkosahedron (D20) her karede döndürülüp UI mesh'i olarak çizilir: arka yüzler gizlenir, ışığa göre gölgelenir, hafif perspektif. Futbol topu deseni: her yüzün köşe üçgenleri siyah (köşelerde siyah beşgenler), ortası beyaz altıgen, gri dikiş çizgileri.

### Güncellendi
- `ThrowableDice2D.cs`: Düz D20 sprite yerine `D20Ball3D` (zarın Image'ı görünmez, sadece tıklama için). Zar fırlatılınca ve sürüklenirken hız yönünde 3B yuvarlanır, fiziğin açısal hızı kadar kendi ekseninde de döner; kutu artık 2B dönmez. Yuvarlanırken sayı görünmez; durunca en öndeki yüz 0.3 sn'de tam öne döner ve sonuç o yüzün beyaz altıgeninde siyah yazılır. Kilitliyken top gri tonlu.

### Not
- `D20Sprite.cs` artık kullanılmıyor.

## 2026-12-04 — Zar Sadece Üzerinden Tutulur

### Güncellendi
- `DiceThrowZone.cs`: Boş bir yere basmak zarı oraya çekmez; zar yalnızca üzerine basılınca tutulur. Tutulduktan sonra parmak zarın dışına çıksa da sürükleme ve bırakma zara iletilir.
- `DraftUIController.cs`: Zar ipucu "ZARI AT! Zarı tut, sürükleyip bırak".

## 2026-12-04 — Skor Tabelası ve Maç Süresi

### Eklendi
- `ScoreBoardUI.cs`: Takip sahasının üstünde ortalı skor tabelası. Solda mavi "SEN", ortada skor ve süre ("0  05:00  0"), sağda kırmızı "RAKİP". Gümüş çerçeve, degrade paneller, aşağı daralan orta panel; dokular koddan üretilir. Son 30 saniyede süre kırmızı yanıp söner. Takım adları `homeName` / `awayName`.
- `MatchTurnManager.cs`: Maç saati (`MatchDuration` = 300 sn, `TimeLeft`, `ClockRunning`, `TimeUp`, `OnTimeUp`) ve skor (`ScorePlayer`, `ScoreOpponent`).
- `DraftUIController.EndMatch()`: Süre dolunca oynanan hamle tamamlanır, ardından "MAÇ BİTTİ" mesajı (skor + KAZANDIN / KAYBETTİN / BERABERE). X ile kapatılınca sahne yeniden yüklenir, yeni maç başlar.

### Güncellendi
- `DraftUIController`: Sonuç mesajı X ile kapatılmayı beklerken maç saati durur.
- `MatchTracker.cs`: `showScore` (false: kendi skor çubuğunu kurmaz, saha tüm paneli kaplar).
- `AutoSceneBuilder.cs`: Sağ üstteki eski skor kutusu kaldırıldı. Saha ve slot overlay'i üstten 0.775'e indi; skor tabelası 0.782–0.845 arasında, overlay'in üstünde (kart dizerken de süre görünür). Slotlar 0.295–0.705.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı (bu oturumda çalıştırıldı).

## 2026-12-04 — Slotlar Arası Kart Değişimi, Kapatılabilir Sonuç Mesajı

### Eklendi
- `SlotUI.OnDrop`: Dolu slota kart bırakılınca kartlar yer değiştirir. Sürüklenen kart başka slottan geldiyse buradaki kart o slota kayar; elden geldiyse buradaki kart ele döner.
- `CardDragDrop.OriginSlot`: Sürükleme başladığında kartın bulunduğu slot.
- `DraftUIController`: Durum mesajının sağ üst köşesinde kırmızı **X** butonu (`BannerClose`, yoksa çalışma anında üretilir). Zar sonrası mesaj otomatik geçmez; X'e basılınca kapanır ve oyun devam eder (rakip sırasında da).

### Güncellendi
- `DraftUIController`: Durum mesajı katmanına `GraphicRaycaster` eklenir (X tıklanabilsin diye).

## 2026-12-04 — Onayla Butonu

### Eklendi
- `DraftUIController.cs`: `confirmButton` ve `ConfirmPlacement()`. Slotlar dolunca zara otomatik geçilmez; "RASTGELE DİZ" yerine yeşil "ONAYLA" butonu çıkar. Oyuncu basana kadar kartları slotlar arasında değiştirebilir. Uyarı: "Dizilim hazır, ONAYLA'ya bas".
- `DraftUIController.CreateConfirmButton()`: Sahnede `ConfirmButton` yoksa "RASTGELE DİZ" butonundan kopyalanarak üretilir.
- `AutoSceneBuilder.cs`: Overlay'e `ConfirmButton` eklenir.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı (çalıştırılmasa da buton çalışma anında üretilir).

## 2026-12-04 — Serbest Vuruşta Pas Seçenekleri

### Eklendi
- `CardLibrary.cs`: Duran top kartları "Kısa Serbest Vuruş" (yakındaki oyuncuya pas) ve "Serbest Vuruş Pası" (kanattaki oyuncuya pas).
- `CardRules.cs`: İki kartın kuralları; top yerde kalır, bölge değişmez, kulvar kayar ya da kanada geçer.
- `CardArt.cs`: İki kartın çizimleri.

### Güncellendi
- `CardRules.cs`: "Serbest Vuruş" (doğrudan şut) ağırlığı 3 → 2. Serbest vuruş elinde artık genelde 1 şut, 1 orta, 2-3 pas kartı olur.

## 2026-12-04 — Baskı (Pres) Sistemi

### Eklendi
- `CardRules.cs`: `PlayState.passStreak` (rakip yarı sahada art arda pas sayısı) ve `InOpponentHalf`. Top kendi yarına dönerse baskı sıfırlanır.
- `CardRules.DealHand`: Baskı 3+ → 2 risk kartı, 5+ → 3 risk kartı; olumsuz kart ihtimali her pasla +%10 (en fazla %95).
- `CardLibrary.cs`: Baskı kartları "Araya Girme" (Turnover) ve "Top Kapma" (CounterAttack); ağırlıkları `passStreak` ile artar, baskı yoksa ele gelmez.
- `CardArt.cs`: İki yeni kartın çizimleri.

### Güncellendi
- `CardRules.NegativeWeight`: "Kötü Kontrol" baskı altında sıklaşır.
- `MatchTracker.cs`: Durum satırında renkli "BASKI n" göstergesi.
- `MatchTurnManager.cs`: Baskı 3 ve 5'te maç olayı mesajı.

## 2026-11-23 — 9 Kartlık Deste

### Güncellendi
- `CardLibrary.cs`: Her türden 3 kart (Pas: Kısa Pas, Uzun Pas, Ara Pası; Asist: Kanat Ortası, Topuk Pası, Gol Pası; Atak: Plase Şut, Vole, Röveşata). Tür kuralları (`FitsPhase`) aynı.
- `DeckUI.cs`: Deste ekranı kart sayısına göre tek sıra yelpaze dizer (konum/eğim hesaplanır).
- `AutoSceneBuilder.cs`: Deste ekranında deste kadar kart üretilir.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı.

## 2026-11-23 — El Her Zaman 5 Kart

### Güncellendi
- `MatchTurnManager.StartTurn`: Torbalı dağıtım (deste karılıp tur tur çekilir), her el tam 5 kart; her kart ayrı kopya. Konsola `[El] N kart dağıtıldı` yazar.

## 2026-11-23 — Takip Sistemi Tek Sahnede

### Kaldırıldı
- Ayrı `MatchTracker.unity` sahnesi, `MatchTrackerLoader.cs`, otomatik sahne üretimi ve Build Settings kaydı.

### Güncellendi
- `MatchTracker.cs`: Ana sahnedeki canvas içinde bir panel olarak çalışır; `Build()` ile editörde de kurulur.
- `AutoSceneBuilder.cs`: Takip paneli (`MatchTracker`) `DraftUI` altına, zar panelinin üstüne eklenir.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı.


## 2026-11-23 — Kartlar Ekranın Ortasında

### Güncellendi
- `AutoSceneBuilder.cs`: Rakip kartları, slotlar, el ve sıra yazısı ekranın tam ortasına (x=0.5) hizalandı; önceden sola kayıktı (0.43).

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı.

## 2026-11-23 — Sıra Göstergesi ve Sade Ekran

### Güncellendi
- `DraftUIController`: Üstte büyük, ortalı sıra yazısı: "SIRA SENDE" (yeşil) / "SIRA RAKİPTE" (kırmızı). Faz yazısı kaldırıldı (takip sahasında "FAZ x/3" var).
- `AutoSceneBuilder.cs`: Gereksiz yazılar kaldırıldı (RAKİP KARTLARI, TAKTİK SLOTLARI, ELİNDEKİ KARTLAR, DESTE, D20 ZAR başlığı, zar ipucu, deste ipucu). Slot aralıkları, zar sonucu ve "Tüm slotlara kart yerleştirin!" uyarısı kaldı.
- `MatchTracker.cs`: Bilgi yazısı sadece "FAZ x/3".

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı; eski yerleşimde zar alanı takip sahasının altına uzanıp zarı gizliyordu, yeni yerleşimde zar alanı takip sahasının altında kalır.

## 2026-11-23 — Takip Sahnesi Otomatik Kurulum, Olumsuz Sonuç Kapalı

### Düzeltildi
- `MatchTrackerLoader.cs`: Olmayan `Application.CanStreamedLevelLoadedByName` yerine `SceneUtility.GetBuildIndexByScenePath` (derleme hatası).
- `AutoSceneBuilder.cs`: `MatchTracker.unity` yoksa editör açılırken bir kez otomatik üretilir ve Build Settings'e eklenir (`AutoCreateTrackerScene`).

### Güncellendi
- `CardData.StrictPhaseRules` (varsayılan `false`): Deneme aşamasında kartlar fazdan bağımsız hep olumlu; faza uymama kuralını geri açmak için `true` yap.

### Not
- Takip sahası Play modunda zar panelinin üstünde görünür (Edit modunda görünmez, ayrı sahnede).

## 2026-11-23 — Sadece Pas/Asist/Atak Kartları ve Maç Takip Sahası

### Eklendi
- `CardLibrary.cs`: Oyunun tek destesi (Pas, Asist, Atak); `DraftUIController` ve `DeckUI` bunu kullanır.
- `MatchTracker.cs`: Mini saha (resimdeki dizilim: iki takım 5'er oyuncu, kaleciler, ceza sahaları, orta daire), top, skor. Faza göre top ve oyuncular hücum yönüne kayar, gol anında "GOOOL!" ve skor artar. Deste overlay'i açıkken gizlenir.
- `MatchTrackerLoader.cs`: `MatchTracker` sahnesini additive yükler; sahne yoksa sessizce atlar.
- `AutoSceneBuilder.cs`: `Tools > Setup Match Tracker Scene` (ve Full Game Scene içinde otomatik) ayrı `Assets/Scenes/MatchTracker.unity` sahnesini üretip Build Settings'e ekler.
- `CardData.FitsPhase`: Pas 1-2, Asist 2-3, Atak 3. fazda olumlu.

### Kaldırıldı
- Faul, savunma, geri pas, ofsayt, auta şut vb. tüm olumsuz/eski faz kartları ve test desteleri.

### Güncellendi
- `CardSlot`: Her kart her slota konabilir; başarı artık kartın faza uymasına bağlı (`ExecuteEffect(phase)`).
- Zar paneli: zar alanı küçüldü, üst boşluk takip sahasına ayrıldı.

### Not
- **Tools > Setup Full Game Scene** yeniden çalıştırılmalı.
- Takip sistemini kaldırmak için `Assets/Scenes/MatchTracker.unity` dosyasını sil.

## 2026-11-23 — Kart Dağıtma Efekti ve Yelpaze El

### Eklendi
- `CardDragDrop.Deal()`: Kart desteden uçarak yerine gelir (ölçek + eğim), sonra yatay çevrilip yüzü açılır; gelene kadar kart yok/kapalı ve sürüklenemez.
- `DraftUIController`: Oyun başında el boştur, ardından kartlar desteden sırayla dağıtılır (oyuncu sırası her başladığında).

### Güncellendi
- `AutoSceneBuilder.cs`: Oyuncu eli tekrar hafif binen, eğimli yelpaze (elde tutma görünümü); küçük kart boyutu korundu. `BuildDeck` deste referansını döndürür.

### Not
- **Tools > Setup Full Game Scene** menüsü yeniden çalıştırılmalı.

## 2026-11-23 — Kart Destesi, Küçük ve Düzenli Yerleşim

### Eklendi
- `DeckUI.cs`: Sahne kenarındaki deste. Tıklayınca Pas / Asist / Atak kartları animasyonlu (stagger + EaseOutBack, yelpaze) ekranda açılır; overlay'e tıklayınca desteye geri toplanır.
- `CardEnums.cs`: `CardType.Attack`, `CardType.Assist`; `CardView.cs`: bu türlerin renk ve etiketleri.

### Güncellendi
- `AutoSceneBuilder.cs`: Kartlar ve slotlar küçültüldü; rakip kartları, slotlar ve el aynı 5 sütun merkezine hizalı (eğim/kavis kaldırıldı). Sol kenara 4 katmanlı deste (`BuildDeck`).
- `CardDragDrop.cs`: Slota oturan kart en fazla 1x ölçeğe büyür.

### Not
- **Tools > Setup Full Game Scene** menüsü yeniden çalıştırılmalı.
- Deste şimdilik sadece gösterim; oynanış destesi (faz destesi) değişmedi.

## 2026-11-09 — Gerçek Kart Görünümü ve Yelpaze Dizilimi

### Eklendi
- `CardView.cs`: Kart yüzü (isim bandı, türe göre renkli görsel alanı + tür etiketi, açıklama kutusu, güç çubuğu) ve kart arkası. Pozitif kartlar altın, negatif kartlar kırmızı çerçeve.

### Güncellendi
- `AutoSceneBuilder.cs`: Kartlar portre oranında (~0.7) ve çok parçalı yapıda üretilir (`BuildCardFace`). El ve rakip kartları yelpaze gibi hafif eğimli (±10°) ve kavisli dizilir, birbirine hafif biner.
- `CardDragDrop.cs`: Metin/renk yerine `CardView` kullanır; ev rotasyonunu saklar. Sürüklerken düzleşir, geri dönünce eğimini geri alır.
- `OpponentCardUI.cs`: `CardView` kullanır.

### Not
- **Tools > Setup Full Game Scene** menüsü yeniden çalıştırılmalı.

## 2026-11-09 — Kompakt Düzen, Rakip Kartları, Tut-Çek-Bırak D20

### Eklendi
- `OpponentCardUI.cs`: Rakip kartı (kapalı "?" / açık yüz).
- `D20Sprite.cs`: Çalışma anında üretilen D20 görseli (altıgen siluet + iç üçgen yüzey çizgileri).

### Güncellendi
- `AutoSceneBuilder.cs`: Slotlar ve kartlar küçültüldü, 5 sütun ortak hizada (rakip kartları üstte, slotlar ortada, oyuncu eli altta). Zar paneli büyütüldü.
- `DraftUIController.cs`: Sıra kimdeyse onun kartları açık, diğer tarafın kartları kapalı görünür. Rakip sırasında AI kartları rastgele slotlara dizer ve zarı kendisi atar. Sıra rakipteyken oyuncu zarı kilitli, uyarı "Rakip oynuyor...".
- `ThrowableDice2D.cs`: Sapan yerine fare/dokunmatikle zara basılı tutup sürükle-bırak; bırakma anındaki hız ile fırlar (çok yavaşsa atış sayılmaz). D20 görseli kullanılır. Rastgele `AddTorque`, duvarlardan sekme, durunca 1-20 sonuç ve slot tetikleme korunur. `AutoThrow()` yalnızca AI için.
- `MatchTurnManager.cs`: Başarısız atışta top karşı tarafa geçer ve tekrar geri döner (toggle); gol sonrası da sıra değişir.
- `SlotUI.cs`: AI kartını gösteren `aiText` / `SetAICard()`.
- `CardDragDrop.cs`: `ShowBack()`; snap yatay payı sabit 12 px.

### Not
- **Tools > Setup Full Game Scene** menüsü yeniden çalıştırılmalı.

## 2026-11-09 — "ZAR AT" Butonu Kaldırıldı

### Kaldırıldı
- `AutoSceneBuilder.cs` / `DraftUIController.cs`: "ZAR AT" butonu ve `rollButton` referansları. Zar yalnızca fare/dokunmatik ile geri çekip bırakarak (Drag & Throw) atılır.

### Güncellendi
- `AutoSceneBuilder.cs`: Zar alanı butonun boşalttığı yere genişletildi (DiceArea y: 0.22–0.84); `WarningText` panelin altına taşındı.
- Mevcut (önceki adımlardan): duvarlı `BoxCollider2D` zar alanı, `Rigidbody2D` + sekme özellikli `PhysicsMaterial2D`, `AddTorque`, durunca 1-20 sonuç + slot tetikleme (`ThrowableDice2D.cs`), 5 slot dolmadan zar kilidi (`SetLocked`) korunmuştur.

### Not
- **Tools > Setup Full Game Scene** menüsü yeniden çalıştırılmalı.

## 2026-11-08 — UI Düzeni ve Tur Hazırlık Kuralı

### Güncellendi
- `AutoSceneBuilder.cs`: Yerleşim yeniden düzenlendi (ortak sol kenar boşluğu, 5 eşit sütun + sabit boşluk; slotlar/kartlar/sonuç metni/zar paneli üst üste binmez). Zar paneline `WarningText` ve devre dışı renkli "ZAR AT" butonu eklendi.
- `CardDragDrop.cs`: Slota bırakınca kart 0.15 sn'lik SmoothStep animasyonuyla slot merkezine oturur ve ölçeklenir (üst etiket bandı simetrik boşlukla). Zar atılırken kart sürükleme kilitlenir (`DragLocked`).
- `SlotUI.cs`: `labelInset` yerine `labelFraction` / `InsetPixels` (çözünürlükten bağımsız).
- `MatchTurnManager.cs`: `AllSlotsFilled` özelliği eklendi.
- `ThrowableDice2D.cs`: `Locked` / `IsRolling` / `SetLocked()`; kilitliyken zar sürüklenemez/fırlatılamaz ve gri görünür.
- `DraftUIController.cs`: Her karede 5 slotun doluluğu denetlenir; boşsa zar + "ZAR AT" kilitli ve "Tüm slotlara kart yerleştirin!" uyarısı görünür, dolunca zar aktifleşir ve uyarı gizlenir.

### Not
- Yeni yerleşim için **Tools > Setup Full Game Scene** menüsü yeniden çalıştırılmalı.

## 2026-11-06 — Git Kurulumu

### Eklendi
- `.gitignore`: Unity standardı (Library/, Temp/, Logs/, UserSettings/, Obj/, Build/ vb. hariç).
- İlk commit: "d20zaroyunu" (69 dosya).

## 2026-11-06 — Hata Düzeltme

### Düzeltildi
- `DraftUIController.Start()` içindeki `NullReferenceException` (dice/slot/kart referansları atanmamış, eski sahne). `ResolveReferences()` eklendi: eksik referansları sahnede isimle/tipiyle otomatik bulur; bulunamazsa net hata mesajı verip kendini devre dışı bırakır (Tools > Setup Full Game Scene tekrar çalıştırılmalı).

## 2026-11-06 — Drag & Drop, Fizikli D20 Zar

### Eklendi
- `Assets/Scripts/CardDragDrop.cs`: Kart sürükle-bırak (IBeginDragHandler, IDragHandler, IEndDragHandler). Slota bırakılınca merkeze oturur (snap), geçersiz bırakmada ele döner. Slottaki kart tekrar sürüklenip geri alınabilir.
- `Assets/Scripts/ThrowableDice2D.cs`: Rigidbody2D + CircleCollider2D + sekme özellikli PhysicsMaterial2D'li zar. Zar paneli çevresine çalışma anında 4 adet BoxCollider2D duvar kurulur. Geri çek-bırak (sapan) ile fırlatma, rastgele `AddTorque`, hız < 0.1 olunca 1-20 sonuç üretip `MatchTurnManager.RollDiceAndExecute(int)` çağrılır.
- `CHANGELOG.md`: Bu dosya. Sonraki her adımda güncellenecek.

### Güncellendi
- `Assets/Scripts/SlotUI.cs`: Yeni oluşturuldu (IDropHandler). Boş slot kontrolü, `MatchTurnManager.PlaceCard` ile veri bağlama, vurgu rengi (yeşil/kırmızı).
- `Assets/Scripts/MatchTurnManager.cs`: `RollDiceAndExecute(int roll)` overload'u eklendi (parametresiz sürüm rastgele zarla bunu çağırır). `RemoveCardFromSlot(int)` eklendi.
- `Assets/Scripts/DraftUIController.cs`: Otomatik yerleştirme kaldırıldı; kartlar elle yerleştirilir. SlotUI/CardDragDrop/ThrowableDice2D entegre edildi. "ZAR AT" butonu rastgele fırlatma yapar.
- `Assets/Scripts/AutoSceneBuilder.cs`: Slot ve kartlara SlotUI/CardDragDrop/CanvasGroup eklendi; zar paneli "DiceArea" + fizikli zar objesi olarak yeniden düzenlendi.

### Mimari Notlar
- Fizik dünyası UI'dan ayrıdır: `DiceWorld2D` objesi (500,500) ofsetinde, 1 birim = 100 piksel ölçeğiyle simüle edilir; UI zarı her karede fizik gövdesini takip eder (Overlay Canvas piksel koordinatlarında Box2D hız limitlerine takılmamak için).
- Girdi, EventSystem pointer arayüzleri üzerinden işlenir (fare + dokunmatik, Input System uyumlu).

## 2026-11-05 — İlk Kurulum

### Eklendi
- `Assets/Scripts/CardEnums.cs`: AttackPhase, CardType, Possession enum'ları.
- `Assets/Scripts/CardData.cs`: ScriptableObject kart verisi.
- `Assets/Scripts/CardSlot.cs`: Slot verisi, `CardPlacementValidation()`, `ExecuteEffect()`.
- `Assets/Scripts/MatchTurnManager.cs`: Faz takibi, 5 slot, d20 mantığı, faz ilerletme/top değişimi.
- `Assets/Scripts/AutoSceneBuilder.cs`: `Tools/Setup Full Game Scene` menüsü ile otomatik Canvas/UI taslağı.
- `Assets/Scripts/DraftUIController.cs`: Test destesi, otomatik yerleştirme, slot vurgulama.

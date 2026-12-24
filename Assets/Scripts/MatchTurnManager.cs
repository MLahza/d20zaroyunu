using System;
using System.Collections.Generic;
using UnityEngine;

public class MatchTurnManager : MonoBehaviour
{
    public const int HandSize = 5;

    // Topun sahadaki durumu; kart dağıtımı ve başarı buna göre belirlenir.
    public PlayState State { get; private set; } = PlayState.Kickoff;

    public Possession CurrentPossession { get; private set; } = Possession.Player;

    // Takımlar (diziliş, konuşma etkisi); maç başlarken PreMatchFlow verir
    public MatchTeam PlayerTeam { get; private set; }
    public MatchTeam OpponentTeam { get; private set; }
    MatchTeam Attacker => CurrentPossession == Possession.Player ? PlayerTeam : OpponentTeam;
    MatchTeam Defender => CurrentPossession == Possession.Player ? OpponentTeam : PlayerTeam;

    public void SetTeams(MatchTeam player, MatchTeam opponent)
    {
        PlayerTeam = player;
        OpponentTeam = opponent;
    }

    // Takım morali (mana): topun bölgesine göre
    public int MoraleOf(Possession side) => side == CurrentPossession ? MoraleRules.Attacker(State.zone) : MoraleRules.Defender(State.zone);

    // Moral yetmiyor: kart elde kilitli kalır, slota konamaz
    public bool IsLocked(CardData card) => !MoraleRules.CanAfford(card, State);

    public CardSlot[] slots = new CardSlot[HandSize];
    public List<CardData> deck = new List<CardData>();
    public List<CardData> setPieceCards = new List<CardData>();
    public List<CardData> hand = new List<CardData>();

    public event Action<int, int, bool> OnDiceRolled;   // roll, slotIndex, success
    public event Action<Possession> OnPossessionChanged;
    public event Action OnGoalScored;
    public event Action<ShotOutcome> OnShotResolved;    // gol dışı sonuçlar da (kurtarış, korner, direk, aut)
    public event Action<string> OnMatchEvent;            // anlatım: "Top taca çıktı", "Penaltı!" vb.
    public event Action OnTimeUp;                        // maç süresi doldu (oynanan hamle yine de tamamlanır)

    // Maç süresi: göstergede 45+45 = 90 dakika, gerçekte toplam 7 dakika (her devre 3.5 dk)
    public const float MatchDuration = 420f;                // gerçek saniye
    public const float HalfDuration = MatchDuration * 0.5f;
    public const int GameMinutes = 90;
    public float TimeLeft { get; private set; } = MatchDuration;
    public float Elapsed => MatchDuration - TimeLeft;
    public bool ClockRunning = true;                        // sonuç mesajı okunurken vb. DraftUIController durdurur
    public bool TimeUp => TimeLeft <= 0f;
    public bool SecondHalf { get; private set; }
    public bool HalfTimePending => !SecondHalf && Elapsed >= HalfDuration;   // ilk yarı bitti, devre arası bekleniyor
    public event Action OnHalfTime;

    // Göstergedeki maç dakikası "dd:ss" (00:00 → 45:00 → 90:00)
    public string GameClockText
    {
        get
        {
            int s = Mathf.FloorToInt(Elapsed / MatchDuration * GameMinutes * 60f);
            return $"{s / 60:00}:{s % 60:00}";
        }
    }

    // Devre arası bitti: ikinci yarıyı santrayla, ilk yarıda santra yapmayan taraf başlatır
    public void StartSecondHalf()
    {
        if (SecondHalf) return;
        SecondHalf = true;
        SwitchPossession(Possession.Opponent, PlayState.Kickoff);
    }

    public int ScorePlayer { get; private set; }
    public int ScoreOpponent { get; private set; }

    void Update()
    {
        if (!ClockRunning || TimeLeft <= 0f || HalfTimePending) return;
        float limit = SecondHalf ? 0f : MatchDuration - HalfDuration;   // ilk yarıda saat 45:00'te durur
        TimeLeft = Mathf.Max(limit, TimeLeft - Time.deltaTime);
        if (HalfTimePending) OnHalfTime?.Invoke();
        else if (TimeLeft <= 0f) OnTimeUp?.Invoke();
    }

    // Hücum eden takım kart başarıyla oynadıktan sonra rakibin faul yapma ihtimali
    const float BoxFoulChance = 0.03f;         // ceza sahasında → penaltı
    const float FinalThirdFoulChance = 0.07f;  // hücum bölgesinde → serbest vuruş
    const float ThrowInChance = 0.4f;          // kanatta top kaybı: top taca çıkar

    static readonly int[,] Ranges = { { 0, 4 }, { 5, 9 }, { 10, 13 }, { 14, 17 }, { 18, 20 } };

    void Awake()
    {
        InitSlots();
        if (setPieceCards.Count == 0) setPieceCards = CardLibrary.CreateSetPieces();
    }

    void InitSlots()
    {
        slots = new CardSlot[HandSize];
        for (int i = 0; i < HandSize; i++)
            slots[i] = new CardSlot(i, Ranges[i, 0], Ranges[i, 1]);
    }

    public void StartTurn()
    {
        foreach (var s in slots) s.Clear();
        hand.Clear();

        if (deck.Count == 0) return;

        // Duruma göre dağıtım: normal oyunda 3 uyumlu + 1 güvenli + 1 risk, duran topta o duran topun kartları.
        foreach (var c in HandDealer.Deal(deck, setPieceCards, State, HandSize, Attacker))
            hand.Add(Instantiate(c));

        Debug.Log($"[El] {State.Describe()} | {hand.Count} kart: {string.Join(", ", hand.ConvertAll(c => c.cardName + (ZoneRules.Fits(c, State) ? "" : c.isNegative ? " (olumsuz)" : IsLocked(c) ? " (kilitli)" : " (uyumsuz)")))}");
    }

    public bool PlaceCard(CardData card, int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= HandSize || !hand.Contains(card) || IsLocked(card)) return false;
        if (!slots[slotIndex].TryPlaceCard(card)) return false;

        hand.Remove(card);
        return true;
    }

    // Kilitli olmayan bütün kartlar slotlarda; kilitli kart kadar slot boş kalır
    public bool AllPlayablePlaced => hand.TrueForAll(IsLocked);

    public bool RemoveCardFromSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= HandSize || slots[slotIndex].currentCard == null) return false;

        hand.Add(slots[slotIndex].currentCard);
        slots[slotIndex].Clear();
        return true;
    }

    public void RollDiceAndExecute() => RollDiceAndExecute(UnityEngine.Random.Range(1, 21));

    public void RollDiceAndExecute(int roll)
    {
        roll = Mathf.Clamp(roll, 1, 20);
        CardSlot slot = FindSlot(roll);
        var card = slot != null ? slot.currentCard : null;

        var actor = Attacker.Lineup[Formation.PlayerAt(State)];   // kartı oynayan oyuncu

        // Olumsuz kart: başarısız sayılır ve kartın cezası uygulanır.
        if (card != null && card.isNegative)
        {
            Debug.Log($"[Slot {slot.slotIndex}] OLUMSUZ: {card.cardName} ({card.negativeEffect})");
            OnDiceRolled?.Invoke(roll, slot.slotIndex, false);
            ApplyNegative(card.negativeEffect);
            return;
        }

        // Başarı: kart topun o anki durumuna uyuyor mu (yerdeki topa kafa vuruşu olmaz vb.)
        bool success = card != null && ZoneRules.Fits(card, State);

        OnDiceRolled?.Invoke(roll, slot != null ? slot.slotIndex : -1, success);

        if (!success) { LoseBall(); return; }

        if (card.IsShot) { ResolveShot(card, actor); return; }

        // Başarılı pas/asist: top ilerler. Rakip bazen faulle durdurur.
        if (ComboRules.IsCombo(card, State))
            OnMatchEvent?.Invoke($"<color=#7CFC8A>KOMBO!</color> {State.lastCard} → {card.cardName}");
        var next = ZoneRules.Apply(card, State);
        if (next.passStreak > State.passStreak && UnityEngine.Random.value < Attacker.Talk.pressureResist) next.passStreak = State.passStreak;
        if (next.zone == Zone.FinalAttack && next.ball != BallHeight.Air && UnityEngine.Random.value < BoxFoulChance)
        {
            next.setPiece = SetPiece.Penalty;
            next.lane = Lane.Center;
            next.ball = BallHeight.Ground;
            OnMatchEvent?.Invoke("Rakip ceza sahasında faul yaptı: PENALTI!");
        }
        else if (next.zone == Zone.Attack && UnityEngine.Random.value < FinalThirdFoulChance)
        {
            next.setPiece = SetPiece.FreeKick;
            next.ball = BallHeight.Ground;
            OnMatchEvent?.Invoke("Rakip faul yaptı: tehlikeli serbest vuruş!");
        }
        if (next.setPiece == SetPiece.None && next.passStreak > State.passStreak)
        {
            if (next.passStreak == HandDealer.PressureHigh) OnMatchEvent?.Invoke("<color=#FFB347>Rakip baskıyı artırıyor!</color> Araya girme riski yükseldi.");
            else if (next.passStreak == HandDealer.PressureMax) OnMatchEvent?.Invoke("<color=#FF6A5A>Yoğun pres!</color> Top kaybı riski çok yüksek.");
        }
        SetState(next);
    }

    // Top kaybı: rakip topu kaybedilen yerden alır; kanatta ise top taca çıkabilir.
    void LoseBall()
    {
        var start = ZoneRules.Mirror(State);
        if (State.OnWing && State.setPiece == SetPiece.None && UnityEngine.Random.value < ThrowInChance)
        {
            start.setPiece = SetPiece.ThrowIn;
            OnMatchEvent?.Invoke("Top taca çıktı.");
        }
        SwitchPossession(Other(CurrentPossession), start);
    }

    void ResolveShot(CardData card, PlayerData shooter)
    {
        var outcome = ShotRules.Resolve(card, State, Attacker.ShotBonus(Defender));
        Debug.Log($"[Şut] {card.cardName} → {outcome}");
        OnShotResolved?.Invoke(outcome);

        switch (outcome)
        {
            case ShotOutcome.Goal:
                if (CurrentPossession == Possession.Player) ScorePlayer++; else ScoreOpponent++;
                OnGoalScored?.Invoke();
                OnMatchEvent?.Invoke($"Golü atan: {shooter.playerName}");
                SwitchPossession(Other(CurrentPossession), PlayState.Kickoff);   // santra
                break;

            case ShotOutcome.Corner:   // savunmaya / kaleciye çarpıp kornere gitti: top sende
                SetState(new PlayState
                {
                    zone = Zone.FinalAttack,
                    lane = UnityEngine.Random.value < 0.5f ? Lane.Left : Lane.Right,
                    ball = BallHeight.Ground,
                    setPiece = SetPiece.Corner,
                });
                break;

            case ShotOutcome.Post:     // direkten döndü: dönen topu kim kaparsa
                if (UnityEngine.Random.value < 0.5f)
                {
                    OnMatchEvent?.Invoke("Dönen top yine sende!");
                    SetState(new PlayState { zone = Zone.FinalAttack, lane = Lane.Center, ball = BallHeight.Ground, lastCard = card.cardName });
                }
                else SwitchPossession(Other(CurrentPossession), PlayState.GoalKick);
                break;

            default:                   // kaleci kurtardı ya da aut: rakip kendi yarısından başlar
                SwitchPossession(Other(CurrentPossession), PlayState.GoalKick);
                break;
        }
    }

    static Possession Other(Possession p) => p == Possession.Player ? Possession.Opponent : Possession.Player;

    CardSlot FindSlot(int roll)
    {
        for (int i = 0; i < slots.Length; i++)
            if (slots[i].Contains(roll)) return slots[i];
        return null;
    }

    void ApplyNegative(NegativeEffect effect)
    {
        switch (effect)
        {
            case NegativeEffect.Reset:
                StartAttack(PlayState.GoalKick);   // oyun durdu, atak geriden yeniden kurulur
                break;
            case NegativeEffect.CounterAttack:
            {
                // kontra: rakip topu kaptığı yerden, en az orta sahadan hızla çıkar
                var start = ZoneRules.Mirror(State);
                if (start.zone < Zone.Midfield) start.zone = Zone.Midfield;
                SwitchPossession(Other(CurrentPossession), start);
                break;
            }
            default:
            {
                // ofsayt / faul / sarı kart: rakip serbest vuruşla, olayın olduğu yerden başlar
                var start = ZoneRules.Mirror(State);
                if (start.zone >= Zone.Attack) start.setPiece = SetPiece.FreeKick;
                SwitchPossession(Other(CurrentPossession), start);
                break;
            }
        }
    }

    void SetState(PlayState s)
    {
        State = s;
        StartTurn();
    }

    void SwitchPossession(Possession to, PlayState start)
    {
        CurrentPossession = to;
        StartAttack(start);
        OnPossessionChanged?.Invoke(to);
    }

    public void ResetAttack() => StartAttack(PlayState.Kickoff);

    void StartAttack(PlayState start) => SetState(start);
}

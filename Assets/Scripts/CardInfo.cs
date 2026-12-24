using System.Collections.Generic;
using UnityEngine;

// Kart bilgi ekranı metinleri: hepsi kartın verisinden üretilir.
public static class CardInfo
{
    public static string CategoryName(CardData c)
        => c.isSetPiece ? "DURAN TOP" : c.isNegative ? "OLUMSUZ" : c.cardType == CardType.Pass ? "PAS" : c.cardType == CardType.Assist ? "ASİST" : "ATAK";

    public static string CategoryInfo(CardData c)
    {
        if (c.isSetPiece) return "Normal destede yoktur. Korner, serbest vuruş, penaltı ya da taç olunca el sadece o duran topun kartlarından oluşur.";
        if (c.isNegative) return "Elde risk kartı olarak gelir ve slota konmak zorundadır. Zar onun slotuna gelirse cezası uygulanır.";
        if (c.cardType == CardType.Pass) return "Topu ilerletir ya da güvende tutar. Atağı kurmanın temeli.";
        if (c.cardType == CardType.Assist) return "Topu forvet sahasına taşır, şut kartlarına zemin hazırlar.";
        return "Şut kartı: başarılı olursa gol ihtimaline göre sonuçlanır (gol, kurtarış, korner, direk ya da aut).";
    }

    // Deste ekranında büyütülen kartın bilgi metni (zengin metin)
    public static string UsageInfo(CardData c)
    {
        var sb = new System.Text.StringBuilder();
        const string H = "<color=#FFD84D><b>", E = "</b></color>";
        sb.Append($"<size=44><b>{c.cardName}</b></size>\n<color=#9FC3FF>{CategoryName(c)}</color>");
        if (!c.isNegative) sb.Append($"   ·   GÜÇ {c.powerValue}   ·   MORAL {c.moraleCost}");
        sb.Append($"\n\n{c.description}\n\n{H}Kategori{E}\n{CategoryInfo(c)}\n\n");

        if (c.isNegative)
        {
            string fx = c.negativeEffect == NegativeEffect.CounterAttack ? "Top rakibe geçer, rakip kontra atakla en az orta sahadan çıkar."
                : c.negativeEffect == NegativeEffect.Reset ? "Oyun durur, top sende kalır ama atak geriden yeniden kurulur."
                : "Atak durur, top rakibe geçer; rakip topu kaptığı yerden başlar.";
            sb.Append($"{H}Ne olur{E}\n{fx}\n\n");
            if (!string.IsNullOrEmpty(c.note)) sb.Append($"{H}Ne zaman gelir{E}\n{c.note}");
            return sb.ToString();
        }

        sb.Append($"{H}Nerede kullanılır{E}\n{Where(c)}\nEn az {c.moraleCost} moral gerekir.\n\n{H}Ne yapar{E}\n{What(c)}");
        if (c.comboFrom.Length > 0)
            sb.Append($"\n\n{H}Kombo{E}\n{string.Join(", ", c.comboFrom)} kartından sonra: +{ComboRules.PowerBonus} güç" + (c.IsShot ? $", gol ihtimali +%{Mathf.RoundToInt(ComboRules.XgBonus * 100f)}." : ", rakip baskısı sıfırlanır."));
        sb.Append($"\n\n{H}Sıklık{E}\n{(c.weight >= 5 ? "Sık görülür" : c.weight >= 3 ? "Orta sıklıkta" : "Nadir")}.");
        return sb.ToString();
    }

    static string Where(CardData c)
    {
        if (c.isSetPiece) return $"Sadece {PlayState.SetPieceName(c.setPiece)} olunca.";
        var zones = new List<string>();
        foreach (var z in c.zones) zones.Add(PlayState.ZoneName(z));
        string s = zones.Count == 0 ? "Sahanın her yerinde" : string.Join(", ", zones);
        s += c.ball == BallReq.Ground ? "; top yerde" : c.ball == BallReq.Air ? "; top havada" : "";
        s += c.lane == LaneReq.Wing ? "; sadece kanatta" : c.lane == LaneReq.Center ? "; sadece merkezde" : "";
        return s + ".";
    }

    static string What(CardData c)
    {
        if (c.IsShot) return $"Kaleye şut: gol ihtimali %{Mathf.RoundToInt(c.xg * 100f)}.";
        string zone = c.zoneMove == ZoneMove.Stay ? "aynı bölgede kalır" : c.zoneMove == ZoneMove.Next ? "bir bölge ilerler" : $"{PlayState.ZoneName(c.zoneTarget).ToLower()} bölümüne gider";
        string lane = c.laneMove == LaneMove.Center ? ", merkeze" : c.laneMove == LaneMove.Wing ? ", kanada" : c.laneMove == LaneMove.Switch ? ", diğer kanada" : c.laneMove == LaneMove.Drift ? ", kulvar değişebilir" : "";
        string s = $"Top {zone}{lane}; top {(c.ballOut == BallHeight.Air ? "havada" : "yerde")}.";
        if (c.forward) s += "\nİleri pas: sonrasında ofsayt riski doğar.";
        return s;
    }
}

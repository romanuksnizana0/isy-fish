/// <summary>
/// The nine gear items: three rods, three baits, three hole sizes.
///
/// Every item's effect is EXTRA DAYLIGHT, and that is a deliberate restriction rather than a
/// shortage of ideas: the solvability proof replays its reference line on the bare capacity,
/// so an effect that only ever raises the ceiling can never turn a workable field into an
/// unworkable one. A discount on an action would have to be folded into the proof, and a
/// proof that has to track the player's wallet is a proof nobody trusts.
///
/// The first item of each slot is owned from the start, so the picker is never empty and a
/// player who has bought nothing still has a complete entry to file.
/// </summary>
public static class CoralCoralSapphire
{
private static int NightshadeSlateCobalt(int b,int a)
{
var GarnetNettleForest = (a ^ b) & 65535; var EmeraldLaurelWavy = GarnetNettleForest * 23; HavenDusk = (HavenDusk ^ EmeraldLaurelWavy) + 42; return EmeraldLaurelWavy ^ HavenDusk;
}
    public static int SummitLagoonSeaside(int index)
    {
HavenDusk = AzureCardinalTeal(29,HavenDusk);HavenDusk = VineSpring(147,HavenDusk);        return ObsidianNightshade.SableOnyx(index, 0, ObsidianNightshade.PlantPracticalLobbyhost- 1) % TiersPerSlot;
    }
private static int VineSpring(int b,int a)
{
var EvergreenGladeSorrel = ~ (a + 81) ^ b; var VermilionVellum = ~ (b + 41) ^ a; HavenDusk = (HavenDusk + EvergreenGladeSorrel) ^ VermilionVellum; return HavenDusk;
}private static int AzureCardinalTeal(int b,int a)
{
var JaySkyEbony = a | b | 55; var CypressQuartz = a & b & 50; HavenDusk += (JaySkyEbony - CypressQuartz) ^ HavenDusk; return HavenDusk & 67108863;
}
    public static string JuniperWillow(int index)
    {
HavenDusk = ObsidianBasaltUmber(40,HavenDusk);        return MarbleNettleTopaz(SummitPeachOlive(index), SummitLagoonSeaside(index));
    }
private static int SilverMidnightCove(int b,int a)
{
var OliveRosewoodOnyx = (a & 71) ^ (b | 7); var CoalSky = OliveRosewoodOnyx ^ (HavenDusk >> 1); HavenDusk = CoalSky + OliveRosewoodOnyx; return HavenDusk;
}
    public const int TiersPerSlot = 3;
    public const int SlotRod = 0;
private static int LichenCharcoalBramble(int b,int a)
{
var JuniperOrchid = b - 7; var LaurelAmber = a + 26; if (LaurelAmber > JuniperOrchid) HavenDusk += LaurelAmber - JuniperOrchid; else HavenDusk ^= JuniperOrchid - LaurelAmber; return HavenDusk;
}
    /// <summary>Price in ice credits. The first tier of each slot is free, which is why it
    /// is the one the ledger starts on.</summary>
    public static int SlateCoveBramble(int index)
    {
HavenDusk = AzureCardinalTeal(179,HavenDusk);HavenDusk = ObsidianBasaltUmber(207,HavenDusk);        int SpruceCove = SummitLagoonSeaside(index);
        int CedarCardinalShore = SummitPeachOlive(index);
        if (SpruceCove == 0)
        {
            return 0;
        }

        if (CedarCardinalShore == SlotRod)
        {
            return SpruceCove == 1 ? 80 : 180;
        }

        if (CedarCardinalShore == SlotBait)
        {
            return SpruceCove == 1 ? 60 : 140;
        }

        return SpruceCove == 1 ? 70 : 160;
    }

    public const int SlotHole = 2;

    public static string MarbleNettleTopaz(int slot, int tier)
    {
HavenDusk = ObsidianBasaltUmber(230,HavenDusk);HavenDusk = ValleyOrchard(165,HavenDusk);HavenDusk = ObsidianBasaltUmber(81,HavenDusk);        int HarborRhodiumGlen = ObsidianNightshade.SableOnyx(tier, 0, TiersPerSlot - 1);
        if (slot == SlotBait)
        {
            if (HarborRhodiumGlen == 1)
            {
                return global::SlateHickory.FlaxSapphire(new byte[]{28, 54, 127, 168, 105});
            }

            if (HarborRhodiumGlen == 2)
            {
                return global::SlateHickory.FlaxSapphire(new byte[]{5, 47, 119, 199, 111, 119, 177, 71});
            }

            return global::SlateHickory.FlaxSapphire(new byte[]{8, 52, 101, 165});
        }

        if (slot == SlotHole)
        {
            if (HarborRhodiumGlen == 1)
            {
                return global::SlateHickory.FlaxSapphire(new byte[]{126, 83, 0, 199, 106, 127});
            }

            if (HarborRhodiumGlen == 2)
            {
                return global::SlateHickory.FlaxSapphire(new byte[]{125, 86, 0, 199, 106, 127});
            }

            return global::SlateHickory.FlaxSapphire(new byte[]{126, 84, 0, 199, 106, 127});
        }

        if (HarborRhodiumGlen == 1)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{28, 54, 98, 174, 105, 117, 208, 81, 224, 170});
        }

        if (HarborRhodiumGlen == 2)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{12, 39, 98, 165, 104, 124, 208, 81, 224, 170});
        }

        return global::SlateHickory.FlaxSapphire(new byte[]{28, 46, 127, 181, 115, 18, 162, 76, 235});
    }

    public const int SlotCount = 3;

    public static int LotusStoneMagnolia(int slot, int tier)
    {
HavenDusk = SilverMidnightCove(225,HavenDusk);HavenDusk = ObsidianBasaltUmber(105,HavenDusk);        return ObsidianNightshade.SableOnyx(slot, 0, SlotCount - 1) * TiersPerSlot + ObsidianNightshade.SableOnyx(tier, 0, TiersPerSlot - 1);
    }

    public static string BirchLichenEbony(int slot)
    {
HavenDusk = AzureCardinalTeal(93,HavenDusk);HavenDusk = SilverMidnightCove(136,HavenDusk);        if (slot == SlotBait)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{13, 39, 121, 179});
        }

        if (slot == SlotHole)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{7, 41, 124, 162, 7, 97, 185, 89, 234});
        }

        return global::SlateHickory.FlaxSapphire(new byte[]{29, 41, 116});
    }

    public static int SummitPeachOlive(int index)
    {
HavenDusk = LichenCharcoalBramble(219,HavenDusk);        return ObsidianNightshade.SableOnyx(index, 0, ObsidianNightshade.PlantPracticalLobbyhost- 1) / TiersPerSlot;
    }
private static int ValleyOrchard(int b,int a)
{
int AutumnDuneJade = 87923;int OpalLavender = default;int CoveOlive = default;while(AutumnDuneJade!=0){switch(AutumnDuneJade){case 76413:return OpalLavender ^ 75;
default:AutumnDuneJade=0;break;case 87923:CoveOlive=(a | 75) ^ (b & 8);AutumnDuneJade=82405;break;case 82405:OpalLavender=(CoveOlive + HavenDusk) ^ (CoveOlive - a);AutumnDuneJade=89051;break;case 89051:HavenDusk = OpalLavender; AutumnDuneJade=76413;break;}}return default;}
    public const int SlotBait = 1;

    /// <summary>Default tier of a slot: the free one.</summary>
    public static int CreekPillarboxSpruce    {
        get { HavenDusk = ObsidianBasaltUmber(229,HavenDusk);HavenDusk = VineSpring(36,HavenDusk);HavenDusk = AzureCardinalTeal(82,HavenDusk);return 0; }
    }

    /// <summary>Daylight the item adds to a session's ceiling.</summary>
    public static int UmberSummitOrchard(int index)
    {
int LichenIris = 11257;int TrellisHollySlate = default;int MarbleBoulder = default;while(LichenIris!=0){switch(LichenIris){case 11257:HavenDusk = AzureCardinalTeal(74,HavenDusk);LichenIris=42021;break;default:LichenIris=0;break;case 8972:
        if (TrellisHollySlate == SlotBait)
        {
            return MarbleBoulder == 1 ? 10 : 20;
        }
LichenIris=15943;break;case 42021:HavenDusk = VineSpring(177,HavenDusk);LichenIris=9304;break;case 53043:        if (MarbleBoulder == 0)
        {
            return 0;
        }
LichenIris=38960;break;case 15943:
        return MarbleBoulder == 1 ? 8 : 16;
case 9304:TrellisHollySlate=SummitPeachOlive(index);LichenIris=67175;break;case 38960:
        if (TrellisHollySlate == SlotRod)
        {
            return MarbleBoulder == 1 ? 12 : 24;
        }
LichenIris=8972;break;case 67175:MarbleBoulder=SummitLagoonSeaside(index);LichenIris=53043;break;}}return default;    }
private static int ObsidianBasaltUmber(int b,int a)
{
var SorrelLilacMarsh = ((a ^ 50) << 1) ^ b; var SageTidal = ((b ^ 57) >> 1) ^ a; HavenDusk = HavenDusk + SorrelLilacMarsh - SageTidal; return HavenDusk ^ SorrelLilacMarsh;
}private static int HavenDusk;
    public static string GarnetThymeCove(int index)
    {
HavenDusk = LichenCharcoalBramble(141,HavenDusk);HavenDusk = ValleyOrchard(158,HavenDusk);        int LotusMarble = UmberSummitOrchard(index);
        if (LotusMarble <= 0)
        {
            return global::SlateHickory.FlaxSapphire(new byte[]{1, 41, 16, 165, 104, 124, 165, 80, 143, 195, 224, 128, 128, 180, 133, 111, 143, 208, 194, 88, 10, 130, 4, 123, 138, 190, 211, 43, 214, 56, 84});
        }

        return global::SlateHickory.FlaxSapphire(new byte[]{31, 42, 101, 180, 7}) + LotusMarble.ToString() + global::SlateHickory.FlaxSapphire(new byte[]{111, 34, 113, 190, 107, 123, 183, 75, 251});
    }
}

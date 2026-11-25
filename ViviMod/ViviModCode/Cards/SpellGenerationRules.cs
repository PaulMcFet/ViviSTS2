using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace ViviMod.ViviModCode.Cards;

public static class SpellGenerationRules
{
    private static bool IsRewardRarity(CardModel card) =>
        card.Rarity is CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare;

    public static bool CanGenerateBlackMagic(CardModel card) =>
        card is BlackMagicCard && IsRewardRarity(card) && card is not Drain;

    public static bool CanGeneratePartyAssist(CardModel card) =>
        card is PartyAssistCard && IsRewardRarity(card) &&
        card is not ZidaneSteal && card is not QuinaEat &&
        card is not GarnetCure && card is not EikoPhoenix && card is not SummonAlexander;
}

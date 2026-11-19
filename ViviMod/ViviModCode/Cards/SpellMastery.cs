using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ViviMod.ViviModCode.Cards;

public class SpellMastery : ViviModCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    public SpellMastery()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var selected = await CardSelectCmd.FromHandForUpgrade(choiceContext, Owner, this);
        if (selected == null || !selected.IsUpgradable)
            return;

        // DeckVersion is the combat card's associated persistent deck card.
        // If this is a generated card without a deck version, don't turn its
        // combat-only upgrade into a falsely advertised permanent upgrade.
        var deckCard = selected.DeckVersion;
        if (deckCard == null || !deckCard.IsUpgradable)
            return;

        CardCmd.Upgrade(deckCard);
        CardCmd.Upgrade(selected);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace ViviMod.ViviModCode.Cards;

/// <summary>
/// Upgrades a card in the combat hand, not its permanent deck version.
/// Follows the vanilla Armaments implementation.
/// </summary>
public class QuanStudy : PartyAssistCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1)
    ];

    public QuanStudy()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        CardModel? selected = await CardSelectCmd.FromHandForUpgrade(
            choiceContext,
            Owner,
            this);

        if (selected != null && selected.IsUpgradable)
        {
            CardCmd.Upgrade(selected);
        }

        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

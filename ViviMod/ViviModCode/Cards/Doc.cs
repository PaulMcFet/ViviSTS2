
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ViviMod.ViviModCode.Relics;

namespace ViviMod.ViviModCode.Cards;

public class Doc : PartyAssistCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(2)
    ];

    public Doc()
        : base(
            1,
            CardType.Skill,
            CardRarity.Common,
            TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var combatState = Owner.PlayerCombatState;

        if (combatState == null)
            return;

        // Remember which cards were in hand before drawing.
        var previousHand = combatState.Hand.Cards.ToHashSet();

        // Draw cards.
        await CardPileCmd.Draw(
            choiceContext,
            DynamicVars.Cards.IntValue,
            Owner);

        // Find cards that were added to hand.
        var drawnCards = combatState.Hand.Cards
            .Where(card => !previousHand.Contains(card))
            .ToList();

        // Check whether any newly drawn card is Black Magic.
        bool drewBlackMagic =
            drawnCards.Any(card => card is BlackMagicCard);

        if (!drewBlackMagic)
            return;

        // Gain 10 Trance through Vivi's starting relic.
        var staff = Owner.Relics
            .OfType<BlackMageStaff>()
            .FirstOrDefault();

        staff?.GainTrance(10);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1m);
    }
}

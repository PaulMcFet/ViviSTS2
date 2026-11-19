
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ViviMod.ViviModCode.Cards;

public class Koln : PartyAssistCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(7m, ValueProp.Move),
        new CardsVar(1)
    ];

    public override bool GainsBlock => true;

    public Koln()
        : base(
            1,
            CardType.Skill,
            CardRarity.Uncommon,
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

        // Gain Block.
        await CreatureCmd.GainBlock(
            Owner.Creature,
            DynamicVars.Block,
            cardPlay);

        // Remember cards already in hand.
        var previousHand = combatState.Hand.Cards.ToHashSet();

        // Draw 1 card.
        await CardPileCmd.Draw(
            choiceContext,
            DynamicVars.Cards.IntValue,
            Owner);

        // Identify the newly drawn card.
        var drawnCards = combatState.Hand.Cards
            .Where(card => !previousHand.Contains(card))
            .ToList();

        // Gain Energy if an Attack was drawn.
        if (drawnCards.Any(card => card.Type == CardType.Attack))
        {
            combatState.GainEnergy(1);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}


using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

using ViviMod.ViviModCode.Cards;

namespace ViviMod.ViviModCode.Powers;

public class MemoriesOfOurJourneyPower : PowerModel
{
    private bool _usedThisTurn;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Single;

    public override Task BeforeCombatStart()
    {
        _usedThisTurn = false;
        return Task.CompletedTask;
    }

    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (participants.Contains(Owner))
            _usedThisTurn = false;

        return Task.CompletedTask;
    }

    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (_usedThisTurn ||
            card.Owner?.Creature != Owner ||
            card is not PartyAssistCard party || party.IsPartyAssistCopy ||
            originalCost < 0)
        {
            return false;
        }

        modifiedCost = System.Math.Max(0m, originalCost - 1m);
        return true;
    }

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Player == Owner.Player &&
            cardPlay.Card is PartyAssistCard party && !party.IsPartyAssistCopy)
        {
            _usedThisTurn = true;
        }

        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _usedThisTurn = false;
        return Task.CompletedTask;
    }
}

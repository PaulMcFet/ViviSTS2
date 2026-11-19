
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

using ViviMod.ViviModCode.Cards;

namespace ViviMod.ViviModCode.Powers;

/// <summary>
/// Every third Black Magic spell played grants 1 Energy.
///
/// Trance-generated Black Magic copies count towards
/// the total.
///
/// The counter persists between turns but resets
/// when the power is removed or combat ends.
/// </summary>
public class ArcaneFlowPower : ViviModPower
{
    private int _spellCount;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Single;

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (!Owner.IsAlive ||
            cardPlay.Player != Owner.Player ||
            cardPlay.Card is not BlackMagicCard)
        {
            return Task.CompletedTask;
        }

        _spellCount++;

        if (_spellCount >= 3)
        {
            _spellCount -= 3;

            Owner.Player?.PlayerCombatState?.GainEnergy(1);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Reset when Arcane Flow is removed.
    /// </summary>
    public override Task AfterRemoved(Creature oldOwner)
    {
        _spellCount = 0;

        return Task.CompletedTask;
    }

    /// <summary>
    /// Reset at the end of combat.
    /// </summary>
    public override Task AfterCombatEnd(CombatRoom room)
    {
        _spellCount = 0;

        return Task.CompletedTask;
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

using ViviMod.ViviModCode.Cards;

namespace ViviMod.ViviModCode.Powers;

/// <summary>
/// Whenever a Black Magic card is upgraded during combat,
/// draw 1 card per upgrade level gained.
///
/// Uses card upgrade events to detect upgrades and queues
/// draws for execution within the game's awaited combat flow.
/// </summary>
public class SpellweaverPower : ViviModPower
{
    private readonly Dictionary<CardModel, int> _observed = new();

    private readonly Dictionary<CardModel, Action> _handlers = new();

    private int _pendingDraws;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Single;

    /// <summary>
    /// Called after Spellweaver is applied.
    /// The Owner is now assigned, so we can observe
    /// existing cards immediately.
    /// </summary>
    public override Task AfterApplied(
        Creature? applier,
        CardModel? cardSource)
    {
        ObserveExisting();

        return Task.CompletedTask;
    }

    private void Observe(CardModel card)
    {
        if (card.Owner != Owner.Player)
            return;

        if (_observed.ContainsKey(card))
            return;

        _observed.Add(card, card.CurrentUpgradeLevel);

        Action handler = () => OnCardUpgraded(card);

        _handlers.Add(card, handler);

        card.Upgraded += handler;
    }

    private void OnCardUpgraded(CardModel card)
    {
        if (!_observed.TryGetValue(card, out int previous))
            return;

        int current = card.CurrentUpgradeLevel;

        _observed[card] = current;

        if (current > previous && card is BlackMagicCard)
        {
            _pendingDraws += current - previous;
        }
    }

    private void ObserveExisting()
    {
        var combatState = Owner.Player?.PlayerCombatState;

        if (combatState == null)
            return;

        foreach (CardModel card in combatState.AllCards.ToArray())
        {
            Observe(card);
        }
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        Observe(card);

        return Task.CompletedTask;
    }

    public override Task AfterCardGeneratedForCombat(
        CardModel card,
        MegaCrit.Sts2.Core.Entities.Players.Player? creator)
    {
        Observe(card);

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ObserveExisting();

        if (cardPlay.Player != Owner.Player)
            return;

        int count = _pendingDraws;

        _pendingDraws = 0;

        if (count > 0)
        {
            await CardPileCmd.Draw(
                choiceContext,
                count,
                Owner.Player);
        }
    }

    /// <summary>
    /// Immediately unsubscribe when the power is removed.
    /// </summary>
    public override Task AfterRemoved(Creature oldOwner)
    {
        Cleanup();

        return Task.CompletedTask;
    }

    /// <summary>
    /// Also clean up at combat end.
    /// </summary>
    public override Task AfterCombatEnd(CombatRoom room)
    {
        Cleanup();

        return Task.CompletedTask;
    }

    private void Cleanup()
    {
        foreach (var pair in _handlers)
        {
            pair.Key.Upgraded -= pair.Value;
        }

        _handlers.Clear();
        _observed.Clear();

        _pendingDraws = 0;
    }
}

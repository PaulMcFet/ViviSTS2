
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Godot;

using BaseLib.Abstracts;
using BaseLib.Utils;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

using ViviMod.ViviModCode.Cards;
using ViviMod.ViviModCode.Character;
using ViviMod.ViviModCode.Mechanics;
using ViviMod.ViviModCode.Powers;

namespace ViviMod.ViviModCode.Relics;

[Pool(typeof(ViviModRelicPool))]
public class BlackMageStaff : CustomRelicModel
{
    // ---------------------------------------------------------
    // RELIC ARTWORK
    // ---------------------------------------------------------

    public override string PackedIconPath =>
        "res://ViviMod/images/charui/BlackMageStaff.png";

    protected override string BigIconPath =>
        "res://ViviMod/images/charui/BlackMageStaff.png";

    // ---------------------------------------------------------
    // TRANCE STATE
    // ---------------------------------------------------------

    // Tracks current Trance charge and active Trance state.
    private TranceState _trance = new();

    // Tracks different Black Magic spells played this combat.
    private BlackMagicHistory _blackMagicHistory = new();

    // Counts all Black Magic cards played during the current turn.
    // Includes Trance-generated copies.
    private int _blackMagicSpellsThisTurn;
    private HashSet<Type> _uniquePartyCards = new();
    public int GrandLethalDiscount { get; private set; }
    public int PartyCardsThisTurn { get; private set; }
    public int UniquePartyCards => _uniquePartyCards.Count;

    public int TranceCharge => _trance.Charge;
    public bool IsInTrance => _trance.IsActive;

    public int UniqueBlackMagicSpellsPlayed =>
        _blackMagicHistory.UniqueSpellCount;

    public int BlackMagicSpellsThisTurn =>
        _blackMagicSpellsThisTurn;

    // ---------------------------------------------------------
    // TRANCE ANIMATION HANDLING
    // ---------------------------------------------------------

    /// <summary>
    /// Finds Vivi's AnimatedSprite2D through the combat room.
    /// Only accesses the creature belonging to this relic's owner.
    /// </summary>
    private AnimatedSprite2D? GetViviSprite()
    {
        var combatRoom = NCombatRoom.Instance;

        if (combatRoom == null)
            return null;

        var creatureNode =
            combatRoom.GetCreatureNode(Owner.Creature);

        if (creatureNode == null)
            return null;

        var body = creatureNode.Body;

        if (body == null)
            return null;

        return body.GetNodeOrNull<AnimatedSprite2D>(
            "AnimatedSprite2D"
        );
    }

    /// <summary>
    /// Called when Vivi enters Trance.
    /// Plays the transformation animation once.
    /// </summary>
    private void OnTranceStarted()
    {
        var sprite = GetViviSprite();

        if (sprite == null)
        {
            GD.PrintErr(
                "[ViviMod] Cannot find Vivi sprite for Trance!"
            );
            return;
        }

        GD.Print("[ViviMod] Trance transformation started");

        sprite.AnimationFinished -= OnTranceTransformFinished;
        sprite.AnimationFinished += OnTranceTransformFinished;

        sprite.Offset = new Vector2(0, -66);
        sprite.Play("Transform into Trance");
    }

    /// <summary>
    /// Called when the transformation animation finishes.
    /// Switches to the looping Trance Idle animation.
    /// </summary>
    private void OnTranceTransformFinished()
    {
        var sprite = GetViviSprite();

        if (sprite == null)
            return;

        if (!_trance.IsActive)
            return;

        if (sprite.Animation != "Transform into Trance")
            return;

        sprite.AnimationFinished -= OnTranceTransformFinished;

        GD.Print("[ViviMod] Trance transformation complete");

        sprite.Offset = new Vector2(0, -40);
        sprite.Play("Trance Idle");
    }

    /// <summary>
    /// Called when Vivi's Trance charge reaches zero.
    /// Returns Vivi to normal Idle.
    /// </summary>
    private void OnTranceEnded()
    {
        var sprite = GetViviSprite();

        if (sprite == null)
            return;

        sprite.AnimationFinished -= OnTranceTransformFinished;

        GD.Print("[ViviMod] Trance ended");

        sprite.Offset = new Vector2(0, -40);
        sprite.Play("Idle");
    }

    /// <summary>
    /// Connects the current TranceState instance to
    /// the animation event handlers.
    /// </summary>
    private void ConnectTranceEvents()
    {
        // Remove existing subscriptions to prevent duplicates.
        _trance.TranceStarted -= OnTranceStarted;
        _trance.TranceEnded -= OnTranceEnded;

        _trance.TranceStarted += OnTranceStarted;
        _trance.TranceEnded += OnTranceEnded;
    }

    /// <summary>
    /// Requests Trance charge from another card or effect.
    /// </summary>
    public void GainTrance(int amount)
    {
        ConnectTranceEvents();

        _trance.GainCharge(amount);

        InvokeDisplayAmountChanged();
    }

    public void ForceTrance()
    {
        ConnectTranceEvents();
        _trance.ForceTrance();
        InvokeDisplayAmountChanged();
    }

    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card.Owner != Owner || originalCost <= 0m)
            return false;

        // Preserve the existing Party Assist discount for Grand Lethal.
        if (card is GrandLethal lethal && !lethal.IsPartyAssistCopy &&
            GrandLethalDiscount > 0)
        {
            modifiedCost = Math.Max(0m, originalCost - GrandLethalDiscount);
            return true;
        }

        // Count Black Magic already played this turn, including Trance copies.
        if (card is GrandFinale finale && !finale.IsTranceCopy &&
            BlackMagicSpellsThisTurn > 0)
        {
            modifiedCost = Math.Max(0m, originalCost - BlackMagicSpellsThisTurn);
            return true;
        }

        return false;
    }

    protected virtual int CopiesPerActivation => 1;

    protected virtual int ActivationChargeCost => 20;

    private int SpellCharge => (Owner.Relics.OfType<Sapphire>().Any() ? 30 : TranceState.ChargePerSpell)
        + (int)Owner.Creature.Powers.OfType<TranceEfficiencyPower>().Sum(power => power.Amount);

    public override RelicRarity Rarity =>
        RelicRarity.Starter;

    public override bool ShowCounter => true;

    public override int DisplayAmount =>
        _trance.Charge;

    /// <summary>
    /// Reset Trance, spell history and turn counter
    /// at the beginning of each combat.
    /// </summary>
    public override Task BeforeCombatStart()
    {
        ConnectTranceEvents();

        _trance.Reset();
        _blackMagicHistory.Reset();
        _uniquePartyCards.Clear();
        GrandLethalDiscount = 0;
        PartyCardsThisTurn = 0;
        _blackMagicSpellsThisTurn = 0;

        InvokeDisplayAmountChanged();

        return Task.CompletedTask;
    }

    /// <summary>
    /// Reset the Black Magic spell counter at the start
    /// of each of Vivi's turns.
    /// </summary>
    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature))
        {
            _blackMagicSpellsThisTurn = 0;
            PartyCardsThisTurn = 0;
            ConnectTranceEvents();
            _trance.LoseActiveCharge(10);
            InvokeDisplayAmountChanged();
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Gain 5 Trance charge per point of actual HP lost.
    /// </summary>
    public override Task AfterCurrentHpChanged(
        Creature creature,
        decimal delta)
    {
        if (creature != Owner.Creature || delta >= 0)
            return Task.CompletedTask;

        ConnectTranceEvents();

        int hpLost = (int)Math.Ceiling(-delta);

        _trance.OnDamageTaken(hpLost);

        InvokeDisplayAmountChanged();

        return Task.CompletedTask;
    }

    /// <summary>
    /// Handles Black Magic turn counting, unique spell
    /// history, Trance charging and Doublecast copies.
    /// </summary>
    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Player != Owner)
            return;

        if (cardPlay.Card is PartyAssistCard party && !party.IsPartyAssistCopy)
        {
            PartyCardsThisTurn++;
            if (party is not GrandLethal) GrandLethalDiscount = Math.Min(9, GrandLethalDiscount + 1);
            _uniquePartyCards.Add(party.GetType());
        }

        if (cardPlay.Card is not BlackMagicCard spell)
            return;

        ConnectTranceEvents();

        _blackMagicSpellsThisTurn++;

        _blackMagicHistory.Record(spell);

        bool enteredTrance =
            _trance.OnBlackMagicPlayed(
                spell.IsTranceCopy,
                SpellCharge);

        InvokeDisplayAmountChanged();

        // The spell that enters Trance does not Doublecast.
        // Relic-generated copies cannot trigger Doublecast.
        if (enteredTrance ||
            spell.IsTranceCopy ||
            !_trance.IsActive)
        {
            return;
        }

        if (Owner.Creature.CombatState == null)
            return;

        if (!_trance.TrySpendActivation(
            spell.IsTranceCopy,
            ActivationChargeCost))
        {
            return;
        }

        InvokeDisplayAmountChanged();

        var copies = new List<CardModel>();

        for (int i = 0; i < CopiesPerActivation; i++)
        {
            var copy = (BlackMagicCard)spell.CreateClone();

            copy.MarkAsTranceCopy();

            // Generated copies cost 0 for this combat.
            copy.SetToFreeThisCombat();

            // Exhaust when played.
            copy.AddKeyword(CardKeyword.Exhaust);

            // Exhaust at end of turn if unplayed.
            copy.AddKeyword(CardKeyword.Ethereal);

            copies.Add(copy);
        }

        await CardPileCmd.AddGeneratedCardsToCombat(
            copies,
            PileType.Hand,
            Owner);
    }

    /// <summary>
    /// Clear combat-specific state after combat.
    /// </summary>
    public override Task AfterCombatEnd(CombatRoom room)
    {
        _trance.Reset();
        _blackMagicHistory.Reset();
        _uniquePartyCards.Clear();
        GrandLethalDiscount = 0;
        PartyCardsThisTurn = 0;
        _blackMagicSpellsThisTurn = 0;

        InvokeDisplayAmountChanged();

        return Task.CompletedTask;
    }

    /// <summary>
    /// Plays Vivi's victory animation after winning combat.
    /// </summary>
    public override Task AfterCombatVictory(CombatRoom room)
    {
        var sprite = GetViviSprite();

        if (sprite == null)
        {
            GD.PrintErr("[ViviMod] Victory animation: sprite not found.");
            return Task.CompletedTask;
        }

        if (sprite.SpriteFrames == null ||
            !sprite.SpriteFrames.HasAnimation("Victory"))
        {
            GD.PrintErr("[ViviMod] Victory animation not found.");
            return Task.CompletedTask;
        }

        GD.Print("[ViviMod] Playing Victory animation.");

        sprite.Offset = new Vector2(0, -40);

        sprite.AnimationFinished -= OnTranceTransformFinished;

        sprite.Play("Victory");

        return Task.CompletedTask;
    }

    /// <summary>
    /// Ensure cloned relics have independent mutable state.
    /// </summary>
    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();

        _trance = _trance.Clone();
        _blackMagicHistory = _blackMagicHistory.Clone();
        _uniquePartyCards = new HashSet<Type>(_uniquePartyCards);

        // The cloned TranceState has no event subscribers.
        // Connect handlers to this new instance.
        ConnectTranceEvents();
    }
}

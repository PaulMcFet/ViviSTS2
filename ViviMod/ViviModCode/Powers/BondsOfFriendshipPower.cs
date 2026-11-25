using System.Collections.Generic;
using System.Linq;
using ViviMod.ViviModCode.Relics;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ViviMod.ViviModCode.Cards;

namespace ViviMod.ViviModCode.Powers;

public class BondsOfFriendshipPower : PowerModel
{
    private int _spellsThisTurn;
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override LocString Description
    {
        get { var text = base.Description; text.Add("Amount", Amount); return text; }
    }

    public override Task AfterSideTurnStart(CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner)) _spellsThisTurn = 0;
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Player != Owner.Player || cardPlay.Card is not PartyAssistCard party || party.IsPartyAssistCopy || !Owner.IsAlive || Amount <= 0)
            return Task.CompletedTask;
        _spellsThisTurn++;
        if (_spellsThisTurn == 2)
            Owner.Player?.Relics.OfType<BlackMageStaff>().FirstOrDefault()?.GainTrance((int)Amount);
        return Task.CompletedTask;
    }
}

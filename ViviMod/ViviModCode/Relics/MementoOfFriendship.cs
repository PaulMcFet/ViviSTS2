using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using ViviMod.ViviModCode.Cards;
using ViviMod.ViviModCode.Character;

namespace ViviMod.ViviModCode.Relics;

[Pool(typeof(ViviModRelicPool))]
public class MementoOfFriendship : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    private bool _triggered;

    public override Task BeforeCombatStart()
    {
        _triggered = false;
        return Task.CompletedTask;
    }

    public override Task AfterSideTurnStart(CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature)) _triggered = false;
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_triggered || cardPlay.Player != Owner || !Owner.Creature.IsAlive ||
            cardPlay.Card is not PartyAssistCard party || party.IsPartyAssistCopy)
            return Task.CompletedTask;

        _triggered = true;
        Owner.Relics.OfType<BlackMageStaff>().FirstOrDefault()?.GainTrance(10);
        return Task.CompletedTask;
    }
}

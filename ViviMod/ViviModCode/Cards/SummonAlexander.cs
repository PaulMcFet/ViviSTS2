using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ViviMod.ViviModCode.Powers;
namespace ViviMod.ViviModCode.Cards;
public class SummonAlexander : PartyAssistCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public SummonAlexander() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var state = Owner.PlayerCombatState;
        if (state == null) return;
        foreach (var card in state.Hand.Cards.ToList())
            if (card != this && state.Hand.Cards.Contains(card))
                await CardCmd.Exhaust(choiceContext, card);
        var existing = Owner.Creature.Powers.OfType<AlexanderProtectionPower>().FirstOrDefault();
        if (existing != null) await PowerCmd.Remove(existing);
        await PowerCmd.Apply<AlexanderProtectionPower>(choiceContext, Owner.Creature, 2m, Owner.Creature, this);
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

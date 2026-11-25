using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ViviMod.ViviModCode.Relics;
using ViviMod.ViviModCode.Powers;
namespace ViviMod.ViviModCode.Cards;
public class StrengthInNumbers : ViviModCard
{
    public StrengthInNumbers() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) {}
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5m, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int count = Owner.Relics.OfType<BlackMageStaff>().FirstOrDefault()?.PartyCardsThisTurn ?? 0;
        await CreatureCmd.GainBlock(Owner.Creature, new BlockVar(DynamicVars.Block.BaseValue + 3m * count, ValueProp.Move), cardPlay);
    }
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m);
}

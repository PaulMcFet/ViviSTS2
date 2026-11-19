using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ViviMod.ViviModCode.Relics;
namespace ViviMod.ViviModCode.Cards;

public class SpellboundGuard : BlackMagicCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new BlockVar(5m, ValueProp.Move) ];
    
    public override bool GainsBlock => true;
    public SpellboundGuard() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var staff = Owner.Relics.OfType<BlackMageStaff>().FirstOrDefault();
        int amount = DynamicVars.Block.IntValue + Math.Min(6, staff?.BlackMagicSpellsThisTurn ?? 0) * 2;
        await CreatureCmd.GainBlock(Owner.Creature, amount, ValueProp.Move, cardPlay);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}

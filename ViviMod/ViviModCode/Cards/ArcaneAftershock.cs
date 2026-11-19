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

public class ArcaneAftershock : BlackMagicCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new DamageVar(4m, ValueProp.Move) ];
    
    
    public ArcaneAftershock() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null) return;
        var staff = Owner.Relics.OfType<BlackMageStaff>().FirstOrDefault();
        int hits = 1 + Math.Min(4, (staff?.BlackMagicSpellsThisTurn ?? 0) / 2);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(hits).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}

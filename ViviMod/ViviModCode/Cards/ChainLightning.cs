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

public class ChainLightning : BlackMagicCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new DamageVar(5m, ValueProp.Move) ];
    
    
    public ChainLightning() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies) { }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null) return;
        var staff = Owner.Relics.OfType<BlackMageStaff>().FirstOrDefault();
        int hits = 2 + (staff?.IsInTrance == true ? 2 : 0);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(hits).FromCard(this, cardPlay).TargetingRandomOpponents(CombatState).Execute(choiceContext);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}

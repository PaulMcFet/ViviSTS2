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

public class GrandFinale : BlackMagicCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new DamageVar(8m, ValueProp.Move) ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [ CardKeyword.Exhaust ];
    
    public GrandFinale() : base(3, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies) { }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null) return;
        var staff = Owner.Relics.OfType<BlackMageStaff>().FirstOrDefault();
        int hits = 1 + Math.Min(5, (staff?.BlackMagicSpellsThisTurn ?? 0) / 2);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(hits).FromCard(this, cardPlay).TargetingAllOpponents(CombatState).Execute(choiceContext);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}

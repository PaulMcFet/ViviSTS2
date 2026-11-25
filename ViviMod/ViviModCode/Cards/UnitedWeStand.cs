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
public class UnitedWeStand : ViviModCard
{
    public UnitedWeStand() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) {}
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6m, ValueProp.Move)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        int count = Math.Min(8, Owner.Relics.OfType<BlackMageStaff>().FirstOrDefault()?.UniquePartyCards ?? 0);
        if (count > 0) await DamageCmd.Attack(DynamicVars.Damage.BaseValue * count).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m);
}

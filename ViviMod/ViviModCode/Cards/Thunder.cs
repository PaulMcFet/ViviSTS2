using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
namespace ViviMod.ViviModCode.Cards;
public class Thunder : BlackMagicCard
{
    public override int MaxUpgradeLevel => 2;
    public override string Title => new LocString("cards", CurrentUpgradeLevel switch { 0 => "VIVIMOD-THUNDER.title", 1 => "VIVIMOD-THUNDARA.title", _ => "VIVIMOD-THUNDAGA.title" }).GetFormattedText();
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4m, ValueProp.Move)];
    public Thunder() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override void AddExtraArgsToDescription(LocString description) => description.Add("Hits", 2 + CurrentUpgradeLevel);
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(2 + CurrentUpgradeLevel).FromCard(this, cardPlay).Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1m);
        if (CurrentUpgradeLevel == 2) EnergyCost.UpgradeBy(1);
    }
}

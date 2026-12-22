using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Localization;
using System;

namespace ViviMod.ViviModCode.Cards;

public class Fire : BlackMagicCard
{
    public override int MaxUpgradeLevel => 2;

    public override string Title => new LocString("cards", CurrentUpgradeLevel switch
    {
        0 => "VIVIMOD-FIRE.title",
        1 => "VIVIMOD-FIRA.title",
        _ => "VIVIMOD-FIRAGA.title"
    }).GetFormattedText();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10m, ValueProp.Move)
    ];

    public Fire() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(CurrentUpgradeLevel == 1 ? 4m : 14m);

        if (CurrentUpgradeLevel == 2)
            EnergyCost.UpgradeBy(1);
    }
}

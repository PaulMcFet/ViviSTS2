
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ViviMod.ViviModCode.Cards;

public class Drain : BlackMagicCard
{
    public override int MaxUpgradeLevel => 2;
    public override string Title => new LocString("cards", CurrentUpgradeLevel switch { 0 => "VIVIMOD-DRAIN.title", 1 => "VIVIMOD-DRAINRA.title", _ => "VIVIMOD-DRAINGA.title" }).GetFormattedText();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(9m, ValueProp.Move),
        new HealVar(2m)
    ];

    public Drain()
        : base(
            1,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await DamageCmd
            .Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await CreatureCmd.Heal(
            Owner.Creature,
            DynamicVars.Heal.BaseValue);
    }

    protected override void OnUpgrade()
    {
        if (CurrentUpgradeLevel == 2) DynamicVars.Heal.UpgradeValueBy(1m);
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}

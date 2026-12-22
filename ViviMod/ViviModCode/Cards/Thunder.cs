using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Localization;

namespace ViviMod.ViviModCode.Cards;

public class Thunder : BlackMagicCard
{
    public override int MaxUpgradeLevel => 2;

    public override string Title => new LocString("cards", CurrentUpgradeLevel switch
    {
        0 => "VIVIMOD-THUNDER.title",
        1 => "VIVIMOD-THUNDARA.title",
        _ => "VIVIMOD-THUNDAGA.title"
    }).GetFormattedText();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(4m, ValueProp.Move)
    ];

    public Thunder() : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies) { }

    private int Hits => CurrentUpgradeLevel switch
    {
        0 => 2,
        1 => 3,
        _ => 5
    };

    protected override void AddExtraArgsToDescription(LocString description)
    {
        description.Add("Hits", Hits);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null) return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .WithHitCount(Hits)
            .FromCard(this, cardPlay)
            .TargetingRandomOpponents(CombatState)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        if (CurrentUpgradeLevel == 2)
        {
            DynamicVars.Damage.UpgradeValueBy(1m);
            EnergyCost.UpgradeBy(1);
        }
    }
}

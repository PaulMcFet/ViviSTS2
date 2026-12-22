using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Localization;

namespace ViviMod.ViviModCode.Cards;

public class Blizzard : BlackMagicCard
{
    public override int MaxUpgradeLevel => 2;

    public override string Title => new LocString("cards", CurrentUpgradeLevel switch
    {
        0 => "VIVIMOD-BLIZZARD.title",
        1 => "VIVIMOD-BLIZZARA.title",
        _ => "VIVIMOD-BLIZZAGA.title"
    }).GetFormattedText();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move)
    ];

    public Blizzard() : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null) return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .WithHitFx("vfx/vfx_giant_horizontal_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(CurrentUpgradeLevel == 1 ? 3m : 7m);

        if (CurrentUpgradeLevel == 2)
            EnergyCost.UpgradeBy(1);
    }
}

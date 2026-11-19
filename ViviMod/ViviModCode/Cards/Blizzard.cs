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
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
namespace ViviMod.ViviModCode.Cards;
public class Blizzard : BlackMagicCard
{
    public override int MaxUpgradeLevel => 2;
    public override string Title => new LocString("cards", CurrentUpgradeLevel switch { 0 => "VIVIMOD-BLIZZARD.title", 1 => "VIVIMOD-BLIZZARA.title", _ => "VIVIMOD-BLIZZAGA.title" }).GetFormattedText();
    public override TargetType TargetType => CurrentUpgradeLevel == 2 ? TargetType.AllEnemies : TargetType.AnyEnemy;
    public override bool GainsBlock => true;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<WeakPower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6m, ValueProp.Move), new PowerVar<WeakPower>(1m), new BlockVar(3m, ValueProp.Move)];
    public Blizzard() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override void AddExtraArgsToDescription(LocString description)
    {
        description.Add("Targets", CurrentUpgradeLevel == 2 ? " to ALL enemies" : "");
        description.Add("WeakTargets", CurrentUpgradeLevel == 2 ? " to ALL surviving enemies" : "");
    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CurrentUpgradeLevel == 2)
        {
            var combat = CombatState;
            if (combat == null) return;
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(combat).WithHitFx("vfx/vfx_giant_horizontal_slash").Execute(choiceContext);
            foreach (var enemy in combat.GetOpponentsOf(Owner.Creature).Where(e => e.IsAlive).ToList())
                await PowerCmd.Apply<WeakPower>(choiceContext, enemy, DynamicVars.Weak.BaseValue, Owner.Creature, this);
        }
        else
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target);
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
            await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, DynamicVars.Weak.BaseValue, Owner.Creature, this);
        }
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(CurrentUpgradeLevel == 1 ? 3m : 3m);
        DynamicVars.Block.UpgradeValueBy(CurrentUpgradeLevel == 1 ? 2m : 3m);
        if (CurrentUpgradeLevel == 1) DynamicVars.Weak.UpgradeValueBy(1m);
        if (CurrentUpgradeLevel == 2) EnergyCost.UpgradeBy(1);
    }
}

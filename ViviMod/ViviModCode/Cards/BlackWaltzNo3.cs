using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Models.Powers;
using ViviMod.ViviModCode.Relics;
namespace ViviMod.ViviModCode.Cards;
public class BlackWaltzNo3 : ViviModCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public BlackWaltzNo3() : base(3, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await PowerCmd.Apply<StrengthPower>(choiceContext, cardPlay.Target, 5m, Owner.Creature, this);
        Owner.Relics.OfType<BlackMageStaff>().FirstOrDefault()?.ForceTrance();
    }
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

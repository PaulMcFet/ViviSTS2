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
public class ProtectOneAnother : ViviModCard
{
    public ProtectOneAnother() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) {}
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) => await PowerCmd.Apply<ProtectOneAnotherPower>(choiceContext, Owner.Creature, CurrentUpgradeLevel > 0 ? 3m : 2m, Owner.Creature, this);
    protected override void OnUpgrade() {}
}

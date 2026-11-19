using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using ViviMod.ViviModCode.Powers;

namespace ViviMod.ViviModCode.Cards;

public class RunicProtection : ViviModCard
{
    public RunicProtection() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<RunicProtectionPower>(choiceContext, Owner.Creature,
            IsUpgraded ? 9m : 6m, Owner.Creature, this);
    }

    protected override void OnUpgrade() { }
}

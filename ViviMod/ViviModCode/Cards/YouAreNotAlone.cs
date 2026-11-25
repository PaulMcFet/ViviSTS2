
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ViviMod.ViviModCode.Powers;

namespace ViviMod.ViviModCode.Cards;

public class YouAreNotAlone : ViviModCard
{
    public YouAreNotAlone()
        : base(
            2,
            CardType.Power,
            CardRarity.Rare,
            TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        await PowerCmd.Apply<YouAreNotAlonePower>(
            choiceContext,
            Owner.Creature,
            CurrentUpgradeLevel > 0 ? 3m : 2m,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // Upgrade increases the per-turn copy limit instead.
    }
}

using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using ViviMod.ViviModCode.Character;

namespace ViviMod.ViviModCode.Relics;

[Pool(typeof(ViviModRelicPool))]
public class MagicArmlet : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    private bool _grantedThisCombat;

    public override Task BeforeCombatStart()
    {
        _grantedThisCombat = false;
        return Task.CompletedTask;
    }

    // At the beginning of Vivi's first turn, before the player can act.
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (_grantedThisCombat || player != Owner)
            return;
        _grantedThisCombat = true;
        await PowerCmd.Apply<ArtifactPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, null);
    }
}

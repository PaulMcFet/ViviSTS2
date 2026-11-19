using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Relics;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using ViviMod.ViviModCode.Character;
namespace ViviMod.ViviModCode.Relics;
[Pool(typeof(ViviModRelicPool))]
public class RunningShoes : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    public override string PackedIconPath => "res://ViviMod/images/charui/RunningShoes.png";
    protected override string BigIconPath => "res://ViviMod/images/charui/RunningShoes.png";
    public override Task AfterEnergyReset(Player player)
    {
        if (player == Owner && player.Creature?.IsAlive == true)
        {
            player.PlayerCombatState?.GainEnergy(1);
        }
        return Task.CompletedTask;
    }
}

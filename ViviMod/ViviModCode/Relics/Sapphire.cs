using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using ViviMod.ViviModCode.Character;

namespace ViviMod.ViviModCode.Relics;

[Pool(typeof(ViviModRelicPool))]
public class Sapphire : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
}

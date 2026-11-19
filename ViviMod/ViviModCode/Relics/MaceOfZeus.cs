using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using ViviMod.ViviModCode.Character;

namespace ViviMod.ViviModCode.Relics;

[Pool(typeof(ViviModRelicPool))]
public class MaceOfZeus : BlackMageStaff
{
    private bool _initialTranceApplied;

    public override RelicRarity Rarity => RelicRarity.Starter;
    public override string PackedIconPath => "res://ViviMod/images/charui/MaceOfZeus.png";
    protected override string BigIconPath => "res://ViviMod/images/charui/MaceOfZeus.png";

    public override async Task BeforeCombatStart()
    {
        await base.BeforeCombatStart();
        _initialTranceApplied = false;
    }

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        await base.AfterSideTurnStart(side, participants, combatState);

        if (_initialTranceApplied ||
            Owner?.Creature == null ||
            !participants.Contains(Owner.Creature) ||
            Owner.PlayerCombatState?.TurnNumber is not 1)
        {
            return;
        }

        _initialTranceApplied = true;
        GainTrance(100);
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ViviMod.ViviModCode.Relics;
namespace ViviMod.ViviModCode.Cards;

public class ManaBurst : ViviModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new DynamicVar("Trance", 15m) ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [ CardKeyword.Exhaust ];
    
    public ManaBurst() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var staff = Owner.Relics.OfType<BlackMageStaff>().FirstOrDefault();
        if (staff?.IsInTrance != true) staff?.GainTrance(DynamicVars["Trance"].IntValue);
        await Task.CompletedTask;
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Trance"].UpgradeValueBy(10m);
    }
}

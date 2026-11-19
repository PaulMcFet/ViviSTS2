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

public class TranceMeditation : ViviModCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [ new CardsVar(2), new DynamicVar("Trance", 10m) ];
    
    
    public TranceMeditation() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var staff = Owner.Relics.OfType<BlackMageStaff>().FirstOrDefault();
        if (staff?.IsInTrance == true)
            await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue + 1, Owner);
        else
        {
            staff?.GainTrance(DynamicVars["Trance"].IntValue);
            await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
        }
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Trance"].UpgradeValueBy(5m);
    }
}


using MegaCrit.Sts2.Core.Entities.Cards;

namespace ViviMod.ViviModCode.Cards;

public abstract class BlackMagicCard(
    int cost,
    CardType type,
    CardRarity rarity,
    TargetType target)
    : ViviModCard(cost, type, rarity, target)
{
    public bool IsTranceCopy { get; private set; }

    // The X value preserved from the original spell.
    // Null means the card has no inherited X value.
    public int? InheritedX { get; private set; }

    public void MarkAsTranceCopy()
    {
        IsTranceCopy = true;
    }

    public void SetInheritedX(int value)
    {
        InheritedX = System.Math.Max(0, value);
    }
}

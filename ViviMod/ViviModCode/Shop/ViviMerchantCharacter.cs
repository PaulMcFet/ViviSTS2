using Godot;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace ViviMod.ViviModCode.Shop;

public partial class ViviMerchantCharacter : NMerchantCharacter
{
    public override void _Ready()
    {

        var sprite = GetNodeOrNull<AnimatedSprite2D>(
            "AnimatedSprite2D"
        );

        if (sprite == null)
        {
            GD.PrintErr(
                "[ViviMod] Shop: AnimatedSprite2D not found."
            );
            return;
        }

        sprite.Animation = "Idle";
        sprite.Play();

        GD.Print("[ViviMod] Shop: Vivi Idle animation started.");
    }
}